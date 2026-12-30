namespace Spectre.Packets.World;

/// <summary>Puts a kite or critter on the anchor at a tile.</summary>
[Packet((byte)PacketTypes.TELeashedEntityAnchorPlaceItem, PacketDirection.ClientToServer)]
public sealed class TELeashedEntityAnchorPlaceItem : PacketBase
{
    public override byte Id => (byte)PacketTypes.TELeashedEntityAnchorPlaceItem;

    public short TileX { get; set; }
    public short TileY { get; set; }
    public short ItemType { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt16(TileX);
        writer.WriteInt16(TileY);
        writer.WriteInt16(ItemType);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        TileX = reader.ReadInt16();
        TileY = reader.ReadInt16();
        ItemType = reader.ReadInt16();
    }
}
