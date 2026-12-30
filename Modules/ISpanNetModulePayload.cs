namespace Spectre.Packets.Modules;

public interface ISpanNetModulePayload
{
    void Serialize(ref PacketWriter writer);

    void Deserialize(ref PacketReader reader);
}
