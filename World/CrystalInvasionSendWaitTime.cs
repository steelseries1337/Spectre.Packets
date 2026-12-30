namespace Spectre.Packets.World;

/// <summary>Ticks left before the next wave of the Old One's Army.</summary>
[Packet((byte)PacketTypes.CrystalInvasionSendWaitTime, PacketDirection.ServerToClient)]
public sealed class CrystalInvasionSendWaitTime : PacketBase
{
    public override byte Id => (byte)PacketTypes.CrystalInvasionSendWaitTime;

    public int WaitTime { get; set; }

    public override void Serialize(ref PacketWriter writer) => writer.WriteInt32(WaitTime);

    public override void Deserialize(ref PacketReader reader) => WaitTime = reader.ReadInt32();
}
