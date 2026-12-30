namespace Spectre.Packets.Player;

/// <summary>Shows the healing number over a player. The server passes it on.</summary>
[Packet((byte)PacketTypes.EffectHeal, PacketDirection.Both)]
public sealed class EffectHealPacket : PacketBase
{
    public override byte Id => (byte)PacketTypes.EffectHeal;

    public byte PlayerSlot { get; set; }
    public short HealAmount { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        writer.WriteInt16(HealAmount);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        HealAmount = reader.ReadInt16();
    }

    public override string ToString()
        => $"EffectHeal(Player={PlayerSlot}, Heal={HealAmount})";
}
