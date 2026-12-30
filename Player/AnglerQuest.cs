namespace Spectre.Packets.Player;

/// <summary>Today's angler quest.</summary>
[Packet((byte)PacketTypes.AnglerQuest, PacketDirection.ServerToClient)]
public sealed class AnglerQuest : PacketBase
{
    public override byte Id => (byte)PacketTypes.AnglerQuest;

    public byte QuestId { get; set; }

    /// <summary>The receiving player already handed it in today.</summary>
    public bool Finished { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(QuestId);
        writer.WriteBoolean(Finished);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        QuestId = reader.ReadByte();
        Finished = reader.ReadBoolean();
    }
}
