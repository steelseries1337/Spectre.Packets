namespace Spectre.Packets.Npc;

/// <summary>One value of an event: credits time or a slime to transform.</summary>
[Packet((byte)PacketTypes.SetMiscEventValues, PacketDirection.Both)]
public sealed class SetMiscEventValues : PacketBase
{
    public override byte Id => (byte)PacketTypes.SetMiscEventValues;

    /// <summary>0 credits roll time, 1 transform copper slime, 2 transform elder slime.</summary>
    public byte EventType { get; set; }

    /// <summary>Ticks left for 0, else the NPC index.</summary>
    public int Value { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(EventType);
        writer.WriteInt32(Value);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        EventType = reader.ReadByte();
        Value = reader.ReadInt32();
    }
}
