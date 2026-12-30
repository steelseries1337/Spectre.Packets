namespace Spectre.Packets.Player;

/// <summary>Plays a dodge on a player. The server passes it on.</summary>
[Packet((byte)PacketTypes.PlayerDodge, PacketDirection.Both)]
public sealed class PlayerDodge : PacketBase
{
    public override byte Id => (byte)PacketTypes.PlayerDodge;

    public byte PlayerSlot { get; set; }

    /// <summary>1 ninja, 2 shadow, 4 Brain of Confusion, 5 mystic sash.</summary>
    public byte DodgeType { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        writer.WriteByte(DodgeType);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        DodgeType = reader.ReadByte();
    }
}
