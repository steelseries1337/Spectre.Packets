namespace Spectre.Packets.Player;

/// <summary>Life of a player. The server passes it on.</summary>
[Packet((byte)PacketTypes.PlayerHp, PacketDirection.Both)]
public sealed class PlayerHp : PacketBase
{
    public override byte Id => (byte)PacketTypes.PlayerHp;

    public byte PlayerSlot { get; set; }

    /// <summary>At 0 or below the player counts as dead.</summary>
    public short StatLife { get; set; }

    /// <summary>The receiver raises values below 20 to 20.</summary>
    public short StatLifeMax { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        writer.WriteInt16(StatLife);
        writer.WriteInt16(StatLifeMax);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        StatLife = reader.ReadInt16();
        StatLifeMax = reader.ReadInt16();
    }
}
