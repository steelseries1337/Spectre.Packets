namespace Spectre.Packets.Player;

/// <summary>Mana of a player. The server stores it and does not pass it on.</summary>
[Packet((byte)PacketTypes.PlayerMana, PacketDirection.Both)]
public sealed class PlayerMana : PacketBase
{
    public override byte Id => (byte)PacketTypes.PlayerMana;

    public byte PlayerSlot { get; set; }
    public short StatMana { get; set; }
    public short StatManaMax { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        writer.WriteInt16(StatMana);
        writer.WriteInt16(StatManaMax);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        StatMana = reader.ReadInt16();
        StatManaMax = reader.ReadInt16();
    }
}
