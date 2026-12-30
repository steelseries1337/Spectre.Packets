namespace Spectre.Packets.Npc;

/// <summary>All buffs of an NPC, the list replaces the one the client has.</summary>
[Packet((byte)PacketTypes.NpcUpdateBuff, PacketDirection.ServerToClient)]
public sealed class NpcUpdateBuff : PacketBase
{
    public override byte Id => (byte)PacketTypes.NpcUpdateBuff;

    public short NpcIndex { get; set; }
    public List<NpcBuffEntry> Buffs { get; } = new();

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt16(NpcIndex);

        foreach (NpcBuffEntry buff in Buffs)
        {
            writer.WriteUInt16(buff.Type);
            writer.WriteUInt16(buff.Time);
        }

        writer.WriteUInt16(0);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        NpcIndex = reader.ReadInt16();
        Buffs.Clear();

        while (!reader.End)
        {
            ushort type = reader.ReadUInt16();
            if (type == 0)
                break;

            ushort time = reader.ReadUInt16();
            Buffs.Add(new NpcBuffEntry(type, time));
        }
    }
}
