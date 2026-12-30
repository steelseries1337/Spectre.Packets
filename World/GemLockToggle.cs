namespace Spectre.Packets.World;

[Packet((byte)PacketTypes.GemLockToggle, PacketDirection.ClientToServer)]
public sealed class GemLockToggle : PacketBase
{
    public override byte Id => (byte)PacketTypes.GemLockToggle;

    public short TileX { get; set; }
    public short TileY { get; set; }
    public bool Enabled { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt16(TileX);
        writer.WriteInt16(TileY);
        writer.WriteBoolean(Enabled);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        TileX = reader.ReadInt16();
        TileY = reader.ReadInt16();
        Enabled = reader.ReadBoolean();
    }
}
