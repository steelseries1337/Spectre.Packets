namespace Spectre.Packets.Player;

/// <summary>Shows the mana number over a player. The server passes it on.</summary>
[Packet((byte)PacketTypes.EffectMana, PacketDirection.Both)]
public sealed class EffectMana : PacketBase
{
    public override byte Id => (byte)PacketTypes.EffectMana;

    public byte PlayerSlot { get; set; }
    public short Amount { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        writer.WriteInt16(Amount);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        Amount = reader.ReadInt16();
    }
}
