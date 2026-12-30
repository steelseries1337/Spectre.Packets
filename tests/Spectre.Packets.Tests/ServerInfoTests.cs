using Spectre.Packets.Connection;
using Xunit;

namespace Spectre.Packets.Tests;

public sealed class ServerInfoTests
{
    [Fact]
    public void Request_IsEmpty()
    {
        ServerInfo parsed = Wire.Read<ServerInfo>([]);

        Assert.True(parsed.IsRequest);
        Assert.Empty(Wire.Write(parsed));
    }

    [Fact]
    public void Answer_EndsWithTheAddress()
    {
        var info = new ServerInfo
        {
            ListenPort = 7777,
            WorldName = "World",
            HostName = "host",
            WorldWidth = 8400,
            IsCrimson = true,
            GameMode = 2,
            MaxPlayers = 8,
            ActivePlayers = 3,
            CrossplaySessionId = "ABCDEFGH12",
            RemoteIp = "203.0.113.7",
            RemotePort = 7788
        };
        byte[] payload =
        [
            0x61, 0x1E, 0, 0, // 7777
            5, .. "World"u8,
            4, .. "host"u8,
            0xD0, 0x20, // 8400
            1,
            2, 0, 0, 0,
            8,
            3,
            10, .. "ABCDEFGH12"u8,
            1,
            11, .. "203.0.113.7"u8,
            0x6C, 0x1E, 0, 0 // 7788
        ];

        Assert.Equal(payload, Wire.Write(info));
        Assert.Equivalent(info, Wire.Read<ServerInfo>(payload), strict: true);
    }

    [Fact]
    public void Answer_WithoutAnAddress_EndsAfterTheFlag()
    {
        var info = new ServerInfo { ListenPort = 1, MaxPlayers = 16, CrossplaySessionId = "S" };

        byte[] payload = Wire.Write(info);
        ServerInfo parsed = Wire.Read<ServerInfo>(payload);

        Assert.Equal([1, (byte)'S', 0], payload[^3..]);
        Assert.Null(parsed.RemoteIp);
        Assert.Equal(0, parsed.RemotePort);
        Assert.Equal(16, parsed.MaxPlayers);
    }
}
