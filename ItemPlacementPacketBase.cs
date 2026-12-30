namespace Spectre.Packets;

/// <summary>An item put into the furniture at a tile: item frame, weapon rack, food platter, display jar.</summary>
public abstract class ItemPlacementPacketBase : PacketBase
{
    public short TileX { get; set; }
    public short TileY { get; set; }
    public short ItemType { get; set; }
    public byte Prefix { get; set; }
    public short Stack { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt16(TileX);
        writer.WriteInt16(TileY);
        writer.WriteInt16(ItemType);
        writer.WriteByte(Prefix);
        writer.WriteInt16(Stack);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        TileX = reader.ReadInt16();
        TileY = reader.ReadInt16();
        ItemType = reader.ReadInt16();
        Prefix = reader.ReadByte();
        Stack = reader.ReadInt16();
    }

    public override void Reset()
    {
        TileX = 0;
        TileY = 0;
        ItemType = 0;
        Prefix = 0;
        Stack = 0;
    }
}
