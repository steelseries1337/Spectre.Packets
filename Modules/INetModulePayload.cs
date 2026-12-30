namespace Spectre.Packets.Modules;

public interface INetModulePayload
{
    ushort ModuleId { get; }

    void Serialize(BinaryWriter bw);

    void Deserialize(BinaryReader br);
}
