namespace Spectre.Packets.Player;

/// <summary>Gives another player a buff in PvP. The server forwards it to that player only.</summary>
[Packet((byte)PacketTypes.PlayerAddBuff, PacketDirection.Both)]
public sealed class PlayerAddBuff : PacketBase
{
    public override byte Id => (byte)PacketTypes.PlayerAddBuff;

    public byte PlayerSlot { get; set; }
    public ushort BuffType { get; set; }

    /// <summary>In ticks.</summary>
    public int Time { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        writer.WriteUInt16(BuffType);
        writer.WriteInt32(Time);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        BuffType = reader.ReadUInt16();
        Time = reader.ReadInt32();
    }
}
