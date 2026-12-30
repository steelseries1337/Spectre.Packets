namespace Spectre.Packets.World;

/// <summary>Marks whether a player counts as the host.</summary>
[Packet((byte)PacketTypes.SetCountsAsHostForGameplay, PacketDirection.ServerToClient)]
public sealed class SetCountsAsHostForGameplay : PacketBase
{
    public override byte Id => (byte)PacketTypes.SetCountsAsHostForGameplay;

    public byte PlayerSlot { get; set; }
    public bool CountsAsHost { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        writer.WriteBoolean(CountsAsHost);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        CountsAsHost = reader.ReadBoolean();
    }
}
