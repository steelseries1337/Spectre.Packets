namespace Spectre.Packets;

public interface IPacket
{
    byte Id { get; }

    void Serialize(BinaryWriter bw);

    void Deserialize(BinaryReader br);

    /// <summary>
    /// Returns the packet to its constructed state. A type that implements it is pooled by <see cref="PacketRegistry"/>.
    /// </summary>
    void Reset() { }
}
