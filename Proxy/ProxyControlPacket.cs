namespace Spectre.Packets.Proxy;

/// <summary>Messages between a proxy and the servers behind it. Not part of the game's protocol.</summary>
[Packet((byte)PacketTypes.ProxyControl, PacketDirection.Both)]
public sealed class ProxyControlPacket : PacketBase
{
    public override byte Id => (byte)PacketTypes.ProxyControl;

    public ProxyControlKind Kind { get; set; }
    public int SessionId { get; set; }

    /// <summary>Copied from a request into its response or error, empty for an event.</summary>
    public Guid RequestId { get; set; }

    public string Channel { get; set; } = string.Empty;
    public string Json { get; set; } = "{}";

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte((byte)Kind);
        writer.WriteInt32(SessionId);
        writer.WriteGuid(RequestId);
        writer.WriteString(Channel);
        writer.WriteString(Json ?? "{}");
    }

    public override void Deserialize(ref PacketReader reader)
    {
        Kind = (ProxyControlKind)reader.ReadByte();
        SessionId = reader.ReadInt32();
        RequestId = reader.ReadGuid();
        Channel = reader.ReadString();
        Json = reader.ReadString();
    }

    public static ProxyControlPacket CreateEvent(string channel, string json = "{}", int sessionId = 0)
        => Create(ProxyControlKind.Event, Guid.Empty, channel, json, sessionId);

    public static ProxyControlPacket CreateRequest(string channel, string json = "{}", int sessionId = 0)
        => Create(ProxyControlKind.Request, Guid.NewGuid(), channel, json, sessionId);

    public static ProxyControlPacket CreateResponse(Guid requestId, string channel, string json = "{}", int sessionId = 0)
        => Create(ProxyControlKind.Response, requestId, channel, json, sessionId);

    public static ProxyControlPacket CreateError(Guid requestId, string channel, string json, int sessionId = 0)
        => Create(ProxyControlKind.Error, requestId, channel, json, sessionId);

    public override string ToString()
        => $"ProxyControl(Kind={Kind}, SessionId={SessionId}, RequestId={RequestId}, Channel=\"{Channel}\")";

    private static ProxyControlPacket Create(ProxyControlKind kind, Guid requestId, string? channel, string? json, int sessionId)
        => new()
        {
            Kind = kind,
            SessionId = sessionId,
            RequestId = requestId,
            Channel = channel ?? string.Empty,
            Json = json ?? "{}",
        };
}
