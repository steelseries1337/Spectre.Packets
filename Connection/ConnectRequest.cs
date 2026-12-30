namespace Spectre.Packets.Connection;

/// <summary>The first message of a client. A wrong version string gets it kicked.</summary>
[Packet((byte)PacketTypes.ConnectRequest, PacketDirection.ClientToServer)]
public sealed class ConnectRequest : PacketBase
{
    public override byte Id => (byte)PacketTypes.ConnectRequest;

    /// <summary>"Terraria" followed by the protocol number.</summary>
    public string Version { get; set; } = ProtocolVersions.CurrentVersionString;

    public override void Serialize(ref PacketWriter writer) => writer.WriteString(Version);
    public override void Deserialize(ref PacketReader reader) => Version = reader.ReadString();
}
