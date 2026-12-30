namespace Spectre.Packets;

/// <summary>Reads and writes a payload without streams. The registry prefers it to <see cref="IPacket"/>.</summary>
public interface ISpanPacket
{
    void Serialize(ref PacketWriter writer);

    void Deserialize(ref PacketReader reader);
}
