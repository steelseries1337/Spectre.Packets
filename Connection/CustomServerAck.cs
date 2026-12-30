namespace Spectre.Packets.Connection;

/// <summary>
/// The client sends the value straight back, the game's server ignores it and never sends it first.
/// Since protocol 329.
/// </summary>
[Packet((byte)PacketTypes.CustomServerAck, PacketDirection.Both)]
public sealed class CustomServerAck : PacketBase
{
    public override byte Id => (byte)PacketTypes.CustomServerAck;

    public int Value { get; set; }

    public override void Serialize(ref PacketWriter writer) => writer.Write7BitEncodedInt(Value);

    public override void Deserialize(ref PacketReader reader) => Value = reader.Read7BitEncodedInt();

    public override void Reset() => Value = 0;

    public override string ToString() => $"CustomServerAck({Value})";
}
