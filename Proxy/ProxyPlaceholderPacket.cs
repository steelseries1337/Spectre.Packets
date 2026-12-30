namespace Spectre.Packets.Proxy;

/// <summary>
/// Older proxy messages on id 67, which the game leaves unused.
/// New ones belong in <see cref="ProxyControlPacket"/>.
/// </summary>
[Packet((byte)PacketTypes.Placeholder, PacketDirection.Both)]
public sealed class ProxyPlaceholderPacket : PacketBase
{
    public override byte Id => (byte)PacketTypes.Unknown67;

    public ProxyPlaceholderKind Kind { get; set; }

    /// <summary>The client's address, the server's name or its host, depending on <see cref="Kind"/>.</summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>Only sent with <see cref="ProxyPlaceholderKind.SwitchServerManual"/>.</summary>
    public ushort Port { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt16((short)Kind);

        if (!HasText(Kind))
            return;

        writer.WriteString(Text);
        if (Kind == ProxyPlaceholderKind.SwitchServerManual)
            writer.WriteUInt16(Port);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        Kind = (ProxyPlaceholderKind)reader.ReadInt16();
        if (!HasText(Kind))
            return;

        Text = reader.End ? string.Empty : reader.ReadString();
        if (Kind == ProxyPlaceholderKind.SwitchServerManual)
            Port = reader.RemainingCount >= sizeof(ushort) ? reader.ReadUInt16() : (ushort)0;
    }

    public static ProxyPlaceholderPacket CreateRealIp(string ip) => new()
    {
        Kind = ProxyPlaceholderKind.RealClientIp,
        Text = ip ?? string.Empty
    };

    public static ProxyPlaceholderPacket CreateSwitchServer(string serverName) => new()
    {
        Kind = ProxyPlaceholderKind.SwitchServer,
        Text = serverName ?? string.Empty
    };

    public static ProxyPlaceholderPacket CreateSwitchServerManual(string host, ushort port) => new()
    {
        Kind = ProxyPlaceholderKind.SwitchServerManual,
        Text = host ?? string.Empty,
        Port = port
    };

    public override string ToString() => $"ProxyPlaceholder(Kind={Kind}, Text=\"{Text}\", Port={Port})";

    private static bool HasText(ProxyPlaceholderKind kind)
        => kind is ProxyPlaceholderKind.RealClientIp
            or ProxyPlaceholderKind.SwitchServer
            or ProxyPlaceholderKind.SwitchServerManual;
}
