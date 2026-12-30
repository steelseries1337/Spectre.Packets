namespace Spectre.Packets.Player;

/// <summary>Plays the use sound of a player's held item. The server passes it on.</summary>
[Packet((byte)PacketTypes.ItemUseSound, PacketDirection.Both)]
public sealed class ItemUseSound : PacketBase
{
    public override byte Id => (byte)PacketTypes.ItemUseSound;

    public byte PlayerSlot { get; set; }

    public override void Serialize(ref PacketWriter writer) => writer.WriteByte(PlayerSlot);

    public override void Deserialize(ref PacketReader reader) => PlayerSlot = reader.ReadByte();
}
