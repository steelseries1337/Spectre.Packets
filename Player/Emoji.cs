namespace Spectre.Packets.Player;

/// <summary>Asks the server to show an emote bubble over the sender.</summary>
[Packet((byte)PacketTypes.Emoji, PacketDirection.ClientToServer)]
public sealed class Emoji : PacketBase
{
    public override byte Id => (byte)PacketTypes.Emoji;

    public byte PlayerSlot { get; set; }
    public byte EmoteId { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        writer.WriteByte(EmoteId);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        EmoteId = reader.ReadByte();
    }
}
