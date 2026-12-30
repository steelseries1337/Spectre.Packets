namespace Spectre.Packets.World;

/// <summary>The name of the chest at a tile.</summary>
[Packet((byte)PacketTypes.ChestName, PacketDirection.Both)]
public sealed class ChestNameUpdate : PacketBase
{
    public override byte Id => (byte)PacketTypes.ChestName;

    public short ChestIndex { get; set; }
    public short TileX { get; set; }
    public short TileY { get; set; }
    public string Name { get; set; } = string.Empty;

    /// <summary>Set it when the server sends the packet, or an empty name is left out. The server reads no name.</summary>
    public bool HasNameData { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt16(ChestIndex);
        writer.WriteInt16(TileX);
        writer.WriteInt16(TileY);

        if (HasNameData || !string.IsNullOrEmpty(Name))
            writer.WriteString(Name);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        ChestIndex = reader.ReadInt16();
        TileX = reader.ReadInt16();
        TileY = reader.ReadInt16();

        HasNameData = !reader.End;
        Name = HasNameData ? reader.ReadString() : string.Empty;
    }
}
