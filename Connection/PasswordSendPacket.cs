namespace Spectre.Packets.Packets;

/// <summary>A wrong password gets the client kicked.</summary>
[Packet((byte)PacketTypes.PasswordSend, PacketDirection.ClientToServer)]
public sealed class PasswordSendPacket : PacketBase
{
    public override byte Id => (byte)PacketTypes.PasswordSend;

    public string Password { get; set; } = string.Empty;

    public override void Serialize(ref PacketWriter writer) => writer.WriteString(Password);

    public override void Deserialize(ref PacketReader reader) => Password = reader.ReadString();

    public override string ToString()
        => $"PasswordSend(PasswordLength={Password?.Length ?? 0})";
}
