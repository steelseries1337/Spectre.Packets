using Spectre.Packets.Connection;
using Spectre.Packets.World;
using Xunit;

namespace Spectre.Packets.Tests;

public sealed class ProtocolVersionsTests
{
    [Fact]
    public void NewPackets_AreWrittenFor329()
    {
        Assert.Equal(329, ProtocolVersions.Current);
        Assert.Equal("Terraria329", new ConnectRequest().Version);
        Assert.Equal(329, new WorldInfo().Protocol);
        Assert.Equal(329, new EmoteBubble().Protocol);
    }

    [Theory]
    [InlineData(ProtocolVersions.V1457, "Terraria325")]
    [InlineData(ProtocolVersions.V1458, "Terraria326")]
    [InlineData(ProtocolVersions.V146, "Terraria329")]
    public void VersionStrings_ConvertBothWays(int protocol, string text)
    {
        Assert.Equal(text, ProtocolVersions.ToVersionString(protocol));
        Assert.True(ProtocolVersions.TryParse(text, out int parsed));
        Assert.Equal(protocol, parsed);
    }

    [Fact]
    public void IsPre146_EndsAt329()
    {
        Assert.True(ProtocolVersions.IsPre146(ProtocolVersions.V1458));
        Assert.False(ProtocolVersions.IsPre146(ProtocolVersions.V146));
    }
}
