namespace Spectre.Packets.Connection;

/// <summary>
/// The server describes itself on connect, an empty one from a client asks for it again.
/// Since protocol 329, mobile since 326.
/// </summary>
[Packet((byte)PacketTypes.ServerInfo, PacketDirection.Both)]
public sealed class ServerInfo : PacketBase
{
    public override byte Id => (byte)PacketTypes.ServerInfo;

    /// <summary>An empty payload, the client's request. Nothing else is written then.</summary>
    public bool IsRequest { get; set; }

    public int ListenPort { get; set; }

    public string WorldName { get; set; } = string.Empty;

    /// <summary>The name of the server's machine.</summary>
    public string HostName { get; set; } = string.Empty;

    /// <summary>In tiles.</summary>
    public ushort WorldWidth { get; set; }

    public bool IsCrimson { get; set; }

    public int GameMode { get; set; }

    /// <summary>The player limit, which the client takes over.</summary>
    public byte MaxPlayers { get; set; }

    public byte ActivePlayers { get; set; }

    /// <summary>Empty from PC.</summary>
    public string CrossplaySessionId { get; set; } = string.Empty;

    /// <summary>The address opened through UPnP, null when there is none.</summary>
    public string? RemoteIp { get; set; }

    /// <summary>Only sent with <see cref="RemoteIp"/>.</summary>
    public int RemotePort { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        if (IsRequest)
            return;

        writer.WriteInt32(ListenPort);
        writer.WriteString(WorldName);
        writer.WriteString(HostName);
        writer.WriteUInt16(WorldWidth);
        writer.WriteBoolean(IsCrimson);
        writer.WriteInt32(GameMode);
        writer.WriteByte(MaxPlayers);
        writer.WriteByte(ActivePlayers);
        writer.WriteString(CrossplaySessionId);

        writer.WriteBoolean(RemoteIp is not null);
        if (RemoteIp is null)
            return;

        writer.WriteString(RemoteIp);
        writer.WriteInt32(RemotePort);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        IsRequest = reader.End;
        if (IsRequest)
        {
            ClearBody();
            return;
        }

        ListenPort = reader.ReadInt32();
        WorldName = reader.ReadString();
        HostName = reader.ReadString();
        WorldWidth = reader.ReadUInt16();
        IsCrimson = reader.ReadBoolean();
        GameMode = reader.ReadInt32();
        MaxPlayers = reader.ReadByte();
        ActivePlayers = reader.ReadByte();
        CrossplaySessionId = reader.ReadString();

        bool hasRemoteAddress = reader.ReadBoolean();
        RemoteIp = hasRemoteAddress ? reader.ReadString() : null;
        RemotePort = hasRemoteAddress ? reader.ReadInt32() : 0;
    }

    private void ClearBody()
    {
        ListenPort = 0;
        WorldName = string.Empty;
        HostName = string.Empty;
        WorldWidth = 0;
        IsCrimson = false;
        GameMode = 0;
        MaxPlayers = 0;
        ActivePlayers = 0;
        CrossplaySessionId = string.Empty;
        RemoteIp = null;
        RemotePort = 0;
    }
}
