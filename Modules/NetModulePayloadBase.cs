using Spectre.Packets.Internal;

namespace Spectre.Packets.Modules;

/// <summary>Base for module payloads that describe their layout once and get the stream overloads for free.</summary>
public abstract class NetModulePayloadBase : INetModulePayload, ISpanNetModulePayload
{
    public abstract ushort ModuleId { get; }

    public abstract void Serialize(ref PacketWriter writer);

    public abstract void Deserialize(ref PacketReader reader);

    public virtual void Serialize(BinaryWriter bw) => BinaryInterop.Write(bw, Serialize);

    /// <inheritdoc cref="PacketBase.Deserialize(BinaryReader)"/>
    public virtual void Deserialize(BinaryReader br) => BinaryInterop.Read(br, Deserialize);
}
