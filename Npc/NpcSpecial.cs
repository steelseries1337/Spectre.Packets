namespace Spectre.Packets.Npc;

/// <summary>A one-off action, chosen by <see cref="Action"/>.</summary>
[Packet((byte)PacketTypes.NpcSpecial, PacketDirection.Both)]
public sealed class NpcSpecial : PacketBase
{
    public override byte Id => (byte)PacketTypes.NpcSpecial;

    /// <summary>A player, for action 4 an NPC.</summary>
    public byte EntitySlot { get; set; }
    public byte Action { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(EntitySlot);
        writer.WriteByte(Action);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        EntitySlot = reader.ReadByte();
        Action = reader.ReadByte();
    }
}
