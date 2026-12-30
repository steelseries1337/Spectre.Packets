namespace Spectre.Packets.Player;

/// <summary>Hides the body of a player who is already dead, for a client that joins.</summary>
[Packet((byte)PacketTypes.DeadPlayer, PacketDirection.ServerToClient)]
public sealed class DeadPlayer : PacketBase
{
    public override byte Id => (byte)PacketTypes.DeadPlayer;

    public byte PlayerSlot { get; set; }

    public override void Serialize(ref PacketWriter writer) => writer.WriteByte(PlayerSlot);

    public override void Deserialize(ref PacketReader reader) => PlayerSlot = reader.ReadByte();
}
