namespace Spectre.Packets.Npc;

/// <summary>Asks to remove a buff from an NPC.</summary>
[Packet((byte)PacketTypes.RequestNPCBuffRemoval, PacketDirection.ClientToServer)]
public sealed class RequestNpcBuffRemoval : PacketBase
{
    public override byte Id => (byte)PacketTypes.RequestNPCBuffRemoval;

    public short NpcIndex { get; set; }
    public ushort BuffType { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt16(NpcIndex);
        writer.WriteUInt16(BuffType);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        NpcIndex = reader.ReadInt16();
        BuffType = reader.ReadUInt16();
    }
}
