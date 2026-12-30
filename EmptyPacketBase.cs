namespace Spectre.Packets;

public abstract class EmptyPacketBase : PacketBase
{
    public override void Serialize(ref PacketWriter writer) { }

    public override void Deserialize(ref PacketReader reader) { }

    public override void Reset() { }
}
