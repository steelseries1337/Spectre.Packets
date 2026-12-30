namespace Spectre.Packets.World;

/// <summary>Places the Eternia Crystal and starts the Old One's Army.</summary>
[Packet((byte)PacketTypes.CrystalInvasionStart, PacketDirection.ClientToServer)]
public sealed class CrystalInvasionStart : PacketBase
{
    public override byte Id => (byte)PacketTypes.CrystalInvasionStart;

    public short TileX { get; set; }
    public short TileY { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt16(TileX);
        writer.WriteInt16(TileY);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        TileX = reader.ReadInt16();
        TileY = reader.ReadInt16();
    }
}
