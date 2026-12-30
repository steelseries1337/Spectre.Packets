namespace Spectre.Packets.World;

[Packet((byte)PacketTypes.TogglePvp, PacketDirection.Both)]
public sealed class PlayerHostile : PacketBase
{
    public override byte Id => (byte)PacketTypes.TogglePvp;

    public byte PlayerSlot { get; set; }
    public bool Hostile { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        writer.WriteBoolean(Hostile);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        Hostile = reader.ReadBoolean();
    }
}
