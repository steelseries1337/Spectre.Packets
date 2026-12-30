namespace Spectre.Packets.Npc;

/// <summary>Ticks until the Moon Lord appears.</summary>
[Packet((byte)PacketTypes.MoonLordCountdown, PacketDirection.ServerToClient)]
public sealed class MoonLordCountdown : PacketBase
{
    public override byte Id => (byte)PacketTypes.MoonLordCountdown;

    public int MaxCountdown { get; set; }
    public int Countdown { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt32(MaxCountdown);
        writer.WriteInt32(Countdown);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        MaxCountdown = reader.ReadInt32();
        Countdown = reader.ReadInt32();
    }
}
