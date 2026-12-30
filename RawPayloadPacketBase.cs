namespace Spectre.Packets;

public abstract class RawPayloadPacketBase : PacketBase
{
    public byte[] Payload { get; set; } = [];

    public override void Serialize(ref PacketWriter writer) => writer.WriteBytes(Payload);

    public override void Deserialize(ref PacketReader reader) => Payload = reader.ReadRemainingBytes();

    public override void Reset() => Payload = [];
}
