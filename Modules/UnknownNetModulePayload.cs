using Spectre.Packets.Internal;

namespace Spectre.Packets.Modules;

public sealed class UnknownNetModulePayload : INetModulePayload, ISpanNetModulePayload
{
    public UnknownNetModulePayload()
    {
    }

    public UnknownNetModulePayload(ushort moduleId, byte[] data)
    {
        ModuleId = moduleId;
        Data = data ?? [];
    }

    public ushort ModuleId { get; set; }
    public byte[] Data { get; set; } = [];

    public void Serialize(BinaryWriter bw) => BinaryInterop.Write(bw, Serialize);

    public void Deserialize(BinaryReader br) => BinaryInterop.Read(br, Deserialize);

    public void Serialize(ref PacketWriter writer) => writer.WriteBytes(Data);

    public void Deserialize(ref PacketReader reader) => Data = reader.ReadRemainingBytes();

    public override string ToString() => $"UnknownNetModule(Id={ModuleId}, Bytes={Data.Length})";
}
