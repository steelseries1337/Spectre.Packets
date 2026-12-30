namespace Spectre.Packets.Npc;

/// <summary>Coins an NPC picked up. A client sends the amount added, the server answers with the total.</summary>
[Packet((byte)PacketTypes.SyncExtraValue, PacketDirection.Both)]
public sealed class SyncExtraValue : PacketBase
{
    public override byte Id => (byte)PacketTypes.SyncExtraValue;

    public short NpcIndex { get; set; }
    public int ExtraValue { get; set; }
    public float PositionX { get; set; }
    public float PositionY { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt16(NpcIndex);
        writer.WriteInt32(ExtraValue);
        writer.WriteSingle(PositionX);
        writer.WriteSingle(PositionY);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        NpcIndex = reader.ReadInt16();
        ExtraValue = reader.ReadInt32();
        PositionX = reader.ReadSingle();
        PositionY = reader.ReadSingle();
    }
}
