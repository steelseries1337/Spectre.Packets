namespace Spectre.Packets.Player;

/// <summary>Counts a world event towards the client's achievements.</summary>
[Packet((byte)PacketTypes.NotifyPlayerOfEvent, PacketDirection.ServerToClient)]
public sealed class NotifyPlayerOfEvent : PacketBase
{
    public override byte Id => (byte)PacketTypes.NotifyPlayerOfEvent;

    public short EventId { get; set; }

    public override void Serialize(ref PacketWriter writer) => writer.WriteInt16(EventId);

    public override void Deserialize(ref PacketReader reader) => EventId = reader.ReadInt16();
}
