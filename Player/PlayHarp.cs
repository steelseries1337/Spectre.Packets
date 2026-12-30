namespace Spectre.Packets.Player;

/// <summary>A note played on an instrument. The server passes it on.</summary>
[Packet((byte)PacketTypes.PlayHarp, PacketDirection.Both)]
public sealed class PlayHarp : PacketBase
{
    public override byte Id => (byte)PacketTypes.PlayHarp;

    public byte PlayerSlot { get; set; }
    public float Pitch { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        writer.WriteSingle(Pitch);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        Pitch = reader.ReadSingle();
    }
}
