namespace Spectre.Packets.World;

/// <summary>Shares of the world taken by hallow, corruption and crimson.</summary>
[Packet((byte)PacketTypes.UpdateGoodEvil, PacketDirection.ServerToClient)]
public sealed class UpdateGoodEvil : PacketBase
{
    public override byte Id => (byte)PacketTypes.UpdateGoodEvil;

    public byte Good { get; set; }
    public byte Evil { get; set; }
    public byte Blood { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(Good);
        writer.WriteByte(Evil);
        writer.WriteByte(Blood);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        Good = reader.ReadByte();
        Evil = reader.ReadByte();
        Blood = reader.ReadByte();
    }
}
