using Spectre.Packets.Internal;

namespace Spectre.Packets;

/// <summary>Base for packets that describe their layout once and get the stream overloads for free.</summary>
public abstract class PacketBase : IPacket, ISpanPacket
{
    public abstract byte Id { get; }

    public abstract void Serialize(ref PacketWriter writer);

    public abstract void Deserialize(ref PacketReader reader);

    public virtual void Serialize(BinaryWriter bw) => BinaryInterop.Write(bw, Serialize);

    /// <summary>Reads the rest of the stream as one payload, so the stream must be seekable and end with this packet.</summary>
    public virtual void Deserialize(BinaryReader br) => BinaryInterop.Read(br, Deserialize);

    /// <inheritdoc cref="IPacket.Reset"/>
    public virtual void Reset()
    {
    }
}
