namespace Spectre.Packets.Npc;

/// <summary>A hit on an NPC. The server ignores it unless <see cref="Generation"/> matches the NPC in the slot.</summary>
[Packet((byte)PacketTypes.NpcStrike, PacketDirection.Both)]
public sealed class NpcDamage : PacketBase
{
    public override byte Id => (byte)PacketTypes.NpcStrike;

    public byte NpcIndex { get; set; }

    /// <summary>Counts how often the slot was reused. Since protocol 325.</summary>
    public byte Generation { get; set; }

    /// <summary>Below zero removes the NPC, only when the server sends it.</summary>
    public short Damage { get; set; }

    public float Knockback { get; set; }

    /// <summary>The direction plus 1.</summary>
    public byte HitDirection { get; set; }

    public byte Crit { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(NpcIndex);
        writer.WriteByte(Generation);
        writer.WriteInt16(Damage);
        writer.WriteSingle(Knockback);
        writer.WriteByte(HitDirection);
        writer.WriteByte(Crit);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        NpcIndex = reader.ReadByte();
        Generation = reader.ReadByte();
        Damage = reader.ReadInt16();
        Knockback = reader.ReadSingle();
        HitDirection = reader.ReadByte();
        Crit = reader.ReadByte();
    }
}
