namespace Spectre.Packets.Player;

/// <summary>Says whether a player slot is in use.</summary>
[Packet((byte)PacketTypes.PlayerActive, PacketDirection.ServerToClient)]
public sealed class PlayerActive : PacketBase
{
    public override byte Id => (byte)PacketTypes.PlayerActive;

    public byte PlayerSlot { get; set; }
    public bool Active { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        writer.WriteBoolean(Active);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        Active = reader.ReadByte() == 1;
    }
}
