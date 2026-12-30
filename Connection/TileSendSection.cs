using Spectre.Packets.Internal;
using Spectre.Packets.Types;

namespace Spectre.Packets.Connection;

/// <summary>
/// A received section is written back byte for byte.
/// To send edited tiles, use <see cref="BuildCompressedPayload"/> or copy them into a new packet.
/// </summary>
[Packet((byte)PacketTypes.TileSendSection, PacketDirection.ServerToClient)]
public sealed class TileSendSection : PacketBase
{
    private byte[]? _receivedPayload;

    public override byte Id => (byte)PacketTypes.TileSendSection;

    public int StartX { get; set; }
    public int StartY { get; set; }
    public short Width { get; set; }
    public short Height { get; set; }

    /// <summary>Row by row, <see cref="Width"/> tiles each.</summary>
    public TileSectionCellData[] Tiles { get; set; } = [];

    /// <summary>Only entries that stand on the top left tile of a chest or dresser are written.</summary>
    public TileSectionChestData[] Chests { get; set; } = [];

    /// <summary>Only entries that stand on the top left tile of a sign are written.</summary>
    public TileSectionSignData[] Signs { get; set; } = [];

    /// <summary>Only entries that stand on the top left tile of a matching object are written.</summary>
    public TileSectionTileEntityEntry[] TileEntities { get; set; } = [];

    public override void Serialize(ref PacketWriter writer)
        => writer.WriteBytes(_receivedPayload ?? BuildCompressedPayload());

    public override void Deserialize(ref PacketReader reader)
    {
        _receivedPayload = reader.ReadRemainingBytes();

        using InflatedSection inflated = TileSectionCompression.Inflate(_receivedPayload);
        var section = new PacketReader(inflated.Span);

        StartX = section.ReadInt32();
        StartY = section.ReadInt32();
        Width = section.ReadInt16();
        Height = section.ReadInt16();
        ReadTiles(ref section);
        ReadMetadata(ref section);
    }

    public override void Reset()
    {
        _receivedPayload = null;
        StartX = 0;
        StartY = 0;
        Width = 0;
        Height = 0;
        Tiles = [];
        Chests = [];
        Signs = [];
        TileEntities = [];
    }

    /// <param name="tileEntityWriter">Writes a tile entity in place of the library's own layout.</param>
    public byte[] BuildCompressedPayload(
        Action<BinaryWriter, TileSectionTileEntityEntry>? tileEntityWriter = null)
    {
        if (Tiles.Length != Width * Height)
        {
            throw new InvalidDataException(
                $"TileSendSection expects {Width * Height} tile(s) for {Width}x{Height}, but got {Tiles.Length}.");
        }

        using var section = new PooledByteBufferWriter(4096);
        var writer = new PacketWriter(section);
        writer.WriteInt32(StartX);
        writer.WriteInt32(StartY);
        writer.WriteInt16(Width);
        writer.WriteInt16(Height);
        WriteTiles(ref writer);
        WriteMetadata(ref writer, section, tileEntityWriter);

        return TileSectionCompression.Deflate(section.WrittenSpan);
    }

    private void ReadTiles(ref PacketReader reader)
    {
        Tiles = new TileSectionCellData[TileSectionCompression.CountTiles(Width, Height)];
        int index = 0;
        while (index < Tiles.Length)
        {
            TileSectionCellData cell = TileCellCodec.Read(ref reader, out int runLength);
            int count = Math.Min(Math.Max(runLength, 0) + 1, Tiles.Length - index);
            Tiles.AsSpan(index, count).Fill(cell);
            index += count;
        }
    }

    private void ReadMetadata(ref PacketReader reader)
    {
        try
        {
            Chests = new TileSectionChestData[reader.ReadInt16()];
            for (int i = 0; i < Chests.Length; i++)
            {
                Chests[i] = new TileSectionChestData
                {
                    ChestId = reader.ReadInt16(),
                    TileX = reader.ReadInt16(),
                    TileY = reader.ReadInt16(),
                    Name = reader.ReadString()
                };
            }

            Signs = new TileSectionSignData[reader.ReadInt16()];
            for (int i = 0; i < Signs.Length; i++)
            {
                Signs[i] = new TileSectionSignData
                {
                    SignId = reader.ReadInt16(),
                    TileX = reader.ReadInt16(),
                    TileY = reader.ReadInt16(),
                    Text = reader.ReadString()
                };
            }

            TileEntities = new TileSectionTileEntityEntry[reader.ReadInt16()];
            for (int i = 0; i < TileEntities.Length; i++)
                TileEntities[i] = TileEntitySectionData.Deserialize(ref reader);
        }
        catch (EndOfStreamException)
        {
            // Some servers stop after the tiles.
            Chests = [];
            Signs = [];
            TileEntities = [];
        }
    }

    private void WriteTiles(ref PacketWriter writer)
    {
        int index = 0;
        while (index < Tiles.Length)
        {
            ref readonly TileSectionCellData cell = ref Tiles[index];
            int next = index + 1;
            if (TileProtocolTables.AllowsCompressionBatching(cell.TileType))
            {
                while (next < Tiles.Length && next - index <= short.MaxValue && Tiles[next].Equals(cell))
                    next++;
            }

            TileCellCodec.Write(ref writer, in cell, next - index - 1);
            index = next;
        }
    }

    private void WriteMetadata(
        ref PacketWriter writer,
        PooledByteBufferWriter section,
        Action<BinaryWriter, TileSectionTileEntityEntry>? tileEntityWriter)
    {
        List<TileSectionChestData> chests = AtAnchors(Chests, static chest => (chest.TileX, chest.TileY), IsChestAnchor);
        writer.WriteInt16((short)chests.Count);
        foreach (TileSectionChestData chest in chests)
        {
            writer.WriteInt16(chest.ChestId);
            writer.WriteInt16(chest.TileX);
            writer.WriteInt16(chest.TileY);
            writer.WriteString(chest.Name);
        }

        List<TileSectionSignData> signs = AtAnchors(Signs, static sign => (sign.TileX, sign.TileY), IsSignAnchor);
        writer.WriteInt16((short)signs.Count);
        foreach (TileSectionSignData sign in signs)
        {
            writer.WriteInt16(sign.SignId);
            writer.WriteInt16(sign.TileX);
            writer.WriteInt16(sign.TileY);
            writer.WriteString(sign.Text);
        }

        List<TileSectionTileEntityEntry> entities = AtAnchors(
            TileEntities,
            static entity => (entity.Data.TileX, entity.Data.TileY),
            IsTileEntityAnchor);
        writer.WriteInt16((short)entities.Count);

        if (tileEntityWriter is null)
        {
            foreach (TileSectionTileEntityEntry entity in entities)
                entity.Data.Serialize(ref writer, entity.EntityId);

            return;
        }

        using var stream = new BinaryWriter(new BufferWriterStream(section));
        foreach (TileSectionTileEntityEntry entity in entities)
            tileEntityWriter(stream, entity);
    }

    private List<T> AtAnchors<T>(
        T[] entries,
        Func<T, (short X, short Y)> position,
        Func<TileSectionCellData, bool> isAnchor)
    {
        var found = new SortedDictionary<int, T>();
        foreach (T entry in entries)
        {
            (short x, short y) = position(entry);
            int column = x - StartX;
            int row = y - StartY;
            if (column < 0 || column >= Width || row < 0 || row >= Height)
                continue;

            int index = row * Width + column;
            if (isAnchor(Tiles[index]))
                found.TryAdd(index, entry);
        }

        return [.. found.Values];
    }

    private static bool IsChestAnchor(TileSectionCellData cell) => cell.IsActive && cell.TileType switch
    {
        TileIds.Containers or TileIds.Containers2 => cell.FrameX % 36 == 0 && cell.FrameY % 36 == 0,
        TileIds.Dressers => cell.FrameX % 54 == 0 && cell.FrameY % 36 == 0,
        _ => false
    };

    private static bool IsSignAnchor(TileSectionCellData cell) => cell.IsActive && cell.TileType switch
    {
        TileIds.Signs or TileIds.Tombstones or TileIds.AnnouncementBox or TileIds.TatteredWoodSign
            => cell.FrameX % 36 == 0 && cell.FrameY % 36 == 0,
        _ => false
    };

    private static bool IsTileEntityAnchor(TileSectionCellData cell) => cell.IsActive && cell.TileType switch
    {
        TileIds.FoodPlatter or TileIds.DeadCellsDisplayJar => cell.FrameX % 18 == 0 && cell.FrameY == 0,
        TileIds.TargetDummy or TileIds.ItemFrame or TileIds.DisplayDoll => cell.FrameX % 36 == 0 && cell.FrameY == 0,
        TileIds.WeaponsRack2 or TileIds.HatRack => cell.FrameX % 54 == 0 && cell.FrameY == 0,
        TileIds.TeleportationPylon => cell.FrameX % 54 == 0 && cell.FrameY % 72 == 0,
        _ => false
    };
}
