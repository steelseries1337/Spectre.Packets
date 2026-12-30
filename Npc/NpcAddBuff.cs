namespace Spectre.Packets.Npc;

/// <summary>Puts a buff on an NPC.</summary>
[Packet((byte)PacketTypes.NpcAddBuff, PacketDirection.ClientToServer)]
public sealed class NpcAddBuff : PacketBase
{
    public override byte Id => (byte)PacketTypes.NpcAddBuff;

    public short NpcIndex { get; set; }
    public ushort BuffType { get; set; }

    /// <summary>In ticks.</summary>
    public short Time { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt16(NpcIndex);
        writer.WriteUInt16(BuffType);
        writer.WriteInt16(Time);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        NpcIndex = reader.ReadInt16();
        BuffType = reader.ReadUInt16();
        Time = reader.ReadInt16();
    }
}
