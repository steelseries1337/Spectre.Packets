namespace Spectre.Packets.Player;

/// <summary>Heals another player. The server passes it on.</summary>
[Packet((byte)PacketTypes.PlayerHealOther, PacketDirection.Both)]
public sealed class PlayerHealOther : PacketBase
{
    public override byte Id => (byte)PacketTypes.PlayerHealOther;

    public byte PlayerSlot { get; set; }

    /// <summary>Ignored unless above 0.</summary>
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
