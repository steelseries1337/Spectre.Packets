namespace Spectre.Packets.Npc;

/// <summary>Damage a debuff did to an NPC. The server passes it to the other players.</summary>
[Packet((byte)PacketTypes.NPCDebuffDamage, PacketDirection.Both)]
public sealed class NpcDebuffDamage : PacketBase
{
    public override byte Id => (byte)PacketTypes.NPCDebuffDamage;

    public byte NpcIndex { get; set; }
    public short Damage { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(NpcIndex);
        writer.WriteInt16(Damage);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        NpcIndex = reader.ReadByte();
        Damage = reader.ReadInt16();
    }
}
