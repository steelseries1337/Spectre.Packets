namespace Spectre.Packets.Npc;

/// <summary>A melee hit on an NPC. The game ignores it since protocol 325.</summary>
[Packet((byte)PacketTypes.NpcItemStrike, PacketDirection.Both)]
public sealed class NpcStrike : PacketBase
{
    public override byte Id => (byte)PacketTypes.NpcItemStrike;

    public short NpcIndex { get; set; }
    public byte PlayerSlot { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt16(NpcIndex);
        writer.WriteByte(PlayerSlot);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        NpcIndex = reader.ReadInt16();
        PlayerSlot = reader.ReadByte();
    }
}
