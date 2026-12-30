using Spectre.Packets.Connection;
using Xunit;

namespace Spectre.Packets.Tests;

public sealed class PlayerPlatformInfoTests
{
    [Fact]
    public void PhoneWithoutAnAccount_SendsFourZeroBytes()
    {
        byte[] payload = [0, 0, 0, 0];

        Assert.Equal(payload, Wire.Write(new PlayerPlatformInfo { Platform = PlayerPlatformType.MOBILE }));

        PlayerPlatformInfo parsed = Wire.Read<PlayerPlatformInfo>(payload);
        Assert.Equal(PlayerPlatformType.MOBILE, parsed.Platform);
        Assert.Equal(string.Empty, parsed.PlayerId);
        Assert.False(parsed.IsHost);
        Assert.Null(parsed.PlatformExtra);
        Assert.Null(parsed.ChatMask);
        Assert.Equal(payload, Wire.Write(parsed));
    }

    [Fact]
    public void HostFlag_MayBeMissing()
    {
        byte[] payload = [3, 2, 3, .. "abc"u8];

        PlayerPlatformInfo parsed = Wire.Read<PlayerPlatformInfo>(payload);

        Assert.Equal(3, parsed.PlayerSlot);
        Assert.Equal(PlayerPlatformType.XBOX, parsed.Platform);
        Assert.Equal("abc", parsed.PlayerId);
        Assert.Null(parsed.IsHost);
        Assert.Equal(payload, Wire.Write(parsed));
    }

    [Fact]
    public void Switch_HasItsNameBeforeTheHostFlag()
    {
        byte[] payload = [5, 5, 2, .. "id"u8, 2, .. "nx"u8, 1];

        PlayerPlatformInfo parsed = Wire.Read<PlayerPlatformInfo>(payload);

        Assert.Equal(PlayerPlatformType.Switch, parsed.Platform);
        Assert.Equal("nx", parsed.PlatformExtra);
        Assert.True(parsed.IsHost);
        Assert.Equal(payload, Wire.Write(parsed));
    }

    [Fact]
    public void GameCenter_HasItsNameAfterTheHostFlag()
    {
        byte[] mask = [.. Enumerable.Range(1, PlayerPlatformInfo.ChatMaskLength).Select(i => (byte)i)];
        byte[] payload = [9, 7, 2, .. "gc"u8, 0, 1, .. "x"u8, .. mask];

        PlayerPlatformInfo parsed = Wire.Read<PlayerPlatformInfo>(payload);

        Assert.Equal(PlayerPlatformType.GameCenter, parsed.Platform);
        Assert.Equal("gc", parsed.PlayerId);
        Assert.Equal("x", parsed.PlatformExtra);
        Assert.False(parsed.IsHost);
        Assert.Equal(mask, parsed.ChatMask);
        Assert.Equal(payload, Wire.Write(parsed));
    }

    [Fact]
    public void ChatMask_ForcesTheHostFlag()
    {
        byte[] mask = new byte[PlayerPlatformInfo.ChatMaskLength];
        mask[4] = 0x10;

        PlayerPlatformInfo parsed = Wire.RoundTrip(
            new PlayerPlatformInfo { Platform = PlayerPlatformType.PC, IsHost = null, ChatMask = mask });

        Assert.False(parsed.IsHost);
        Assert.Equal(mask, parsed.ChatMask);
    }

    [Fact]
    public void ChatMask_OfAnotherLength_IsRefused()
    {
        Assert.Throws<InvalidOperationException>(() => Wire.Write(new PlayerPlatformInfo { ChatMask = new byte[8] }));
        Assert.ThrowsAny<Exception>(() => Wire.Read<PlayerPlatformInfo>([0, 0, 0, 0, .. new byte[10]]));
    }
}
