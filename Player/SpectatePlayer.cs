namespace Spectre.Packets.Player;

/// <summary>A client asks to watch a player, the server tells clients who watches whom.</summary>
[Packet((byte)PacketTypes.SpectatePlayer, PacketDirection.Both)]
public sealed class SpectatePlayer : PacketBase
{
    public override byte Id => (byte)PacketTypes.SpectatePlayer;

    public byte PlayerSlot { get; set; }

    /// <summary>-1 to stop.</summary>
    public short TargetPlayer { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        writer.WriteInt16(TargetPlayer);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        TargetPlayer = reader.ReadInt16();
    }
}
