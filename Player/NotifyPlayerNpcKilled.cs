namespace Spectre.Packets.Player;

/// <summary>Counts an NPC kill towards the client's achievements.</summary>
[Packet((byte)PacketTypes.NotifyPlayerNpcKilled, PacketDirection.ServerToClient)]
public sealed class NotifyPlayerNpcKilled : PacketBase
{
    public override byte Id => (byte)PacketTypes.NotifyPlayerNpcKilled;

    public short NpcNetId { get; set; }

    public override void Serialize(ref PacketWriter writer) => writer.WriteInt16(NpcNetId);

    public override void Deserialize(ref PacketReader reader) => NpcNetId = reader.ReadInt16();
}
