namespace Spectre.Packets.Player;

/// <summary>Angler and golf totals of a player. The server passes it on.</summary>
[Packet((byte)PacketTypes.NumberOfAnglerQuestsCompleted, PacketDirection.Both)]
public sealed class NumberOfAnglerQuestsCompleted : PacketBase
{
    public override byte Id => (byte)PacketTypes.NumberOfAnglerQuestsCompleted;

    public byte PlayerSlot { get; set; }
    public int AnglerQuestsFinished { get; set; }
    public int GolferScoreAccumulated { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        writer.WriteInt32(AnglerQuestsFinished);
        writer.WriteInt32(GolferScoreAccumulated);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        AnglerQuestsFinished = reader.ReadInt32();
        GolferScoreAccumulated = reader.ReadInt32();
    }
}
