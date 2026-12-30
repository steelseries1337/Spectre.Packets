namespace Spectre.Packets.Connection;

/// <summary>Sent while joining by a client that was given a host token. A match makes its player the host.</summary>
[Packet((byte)PacketTypes.HostToken, PacketDirection.ClientToServer)]
public sealed class HostToken : PacketBase
{
    public override byte Id => (byte)PacketTypes.HostToken;

    public string Token { get; set; } = string.Empty;

    public override void Serialize(ref PacketWriter writer) => writer.WriteString(Token);

    public override void Deserialize(ref PacketReader reader) => Token = reader.ReadString();
}
