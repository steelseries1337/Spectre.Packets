using Spectre.Packets.Types;

namespace Spectre.Packets.World;

/// <summary>A rectangle of tiles, column by column. Only squares sent by the server carry liquid.</summary>
[Packet((byte)PacketTypes.TileSendSquare, PacketDirection.Both)]
public sealed class TileSendSquare : PacketBase
{
    public override byte Id => (byte)PacketTypes.TileSendSquare;

    public short TileX { get; set; }
    public short TileY { get; set; }
    public byte Width { get; set; }
    public byte Height { get; set; }
    public TileChangeType ChangeType { get; set; }
    public TileSquareCellData[] Tiles { get; set; } = [];

    public override void Serialize(ref PacketWriter writer)
    {
        ValidateTileCount();

        writer.WriteInt16(TileX);
        writer.WriteInt16(TileY);
        writer.WriteByte(Width);
        writer.WriteByte(Height);
        writer.WriteByte((byte)ChangeType);

        for (int i = 0; i < Tiles.Length; i++)
            Tiles[i].Serialize(ref writer);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        TileX = reader.ReadInt16();
        TileY = reader.ReadInt16();
        Width = reader.ReadByte();
        Height = reader.ReadByte();
        ChangeType = (TileChangeType)reader.ReadByte();

        Tiles = new TileSquareCellData[Width * Height];
        for (int i = 0; i < Tiles.Length; i++)
        {
            TileSquareCellData tile = new();
            tile.Deserialize(ref reader);
            Tiles[i] = tile;
        }
    }

    public override void Reset()
    {
        TileX = 0;
        TileY = 0;
        Width = 0;
        Height = 0;
        ChangeType = TileChangeType.None;
        Tiles = [];
    }

    private void ValidateTileCount()
    {
        int expectedCount = Width * Height;
        if (Tiles.Length != expectedCount)
        {
            throw new InvalidDataException(
                $"TileSendSquare expects {expectedCount} tile(s) for {Width}x{Height}, but got {Tiles.Length}.");
        }
    }
}
