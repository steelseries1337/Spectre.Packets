using Spectre.Packets.Types;
using Spectre.Packets.World;
using Xunit;

namespace Spectre.Packets.Tests;

public sealed class EmoteBubbleTests
{
    private const EmoteBubbleAnchorType Npc = EmoteBubbleAnchorType.Npc;
    private const EmoteBubbleAnchorType Player = EmoteBubbleAnchorType.Player;
    private const EmoteBubbleAnchorType Projectile = EmoteBubbleAnchorType.Projectile;
    private const EmoteBubbleAnchorType None = EmoteBubbleAnchorType.None;

    // Bubble id 42, anchor kind, anchor, 360 ticks, emote.
    [Theory]
    [InlineData(Player, 7, 9, new byte[] { 42, 0, 0, 0, 1, 7, 0x68, 0x01, 9 })]
    [InlineData(Player, 7, 200, new byte[] { 42, 0, 0, 0, 1, 7, 0x68, 0x01, 200 })]
    [InlineData(Projectile, 0x01020304, 9, new byte[] { 42, 0, 0, 0, 2, 4, 3, 2, 1, 0x68, 0x01, 9 })]
    [InlineData(None, 0, 9, new byte[] { 42, 0, 0, 0, 3, 0x68, 0x01, 9 })]
    public void Protocol329_IsToldByTheLength(EmoteBubbleAnchorType anchorType, int anchor, byte emote, byte[] payload)
        => AssertReads(payload, protocol329: true, anchorType, anchor, emote);

    [Theory]
    [InlineData(Player, 7, 0, new byte[] { 42, 0, 0, 0, 1, 7, 0, 0x68, 0x01, 0 })]
    [InlineData(Player, 7, 127, new byte[] { 42, 0, 0, 0, 1, 7, 0, 0x68, 0x01, 127 })]
    [InlineData(Player, 7, 128, new byte[] { 42, 0, 0, 0, 1, 7, 0, 0x68, 0x01, 128 })]
    [InlineData(Npc, 300, 150, new byte[] { 42, 0, 0, 0, 0, 0x2C, 0x01, 0x68, 0x01, 150 })]
    public void EarlierProtocols_HaveATwoByteAnchor(EmoteBubbleAnchorType anchorType, int anchor, byte emote, byte[] payload)
        => AssertReads(payload, protocol329: false, anchorType, anchor, emote);

    [Fact]
    public void Removal_IsTheIdAnd255()
    {
        byte[] payload = [42, 0, 0, 0, 255];

        EmoteBubble parsed = Wire.Read<EmoteBubble>(payload);

        Assert.True(parsed.IsRemoval);
        Assert.Equal(42, parsed.BubbleId);
        Assert.Equal(payload, Wire.Write(parsed));
    }

    [Fact]
    public void Metadata_IsReadWhenPresent()
    {
        var bubble = new EmoteBubble
        {
            BubbleId = 7,
            AnchorType = Npc,
            AnchorMeta = 3,
            LifeTime = 90,
            EmoteId = 200,
            HasMetadata = true,
            Metadata = -1234,
            Protocol = ProtocolVersions.V1458
        };

        EmoteBubble parsed = Wire.RoundTrip(bubble);

        Assert.Equal(200, parsed.EmoteId);
        Assert.True(parsed.HasMetadata);
        Assert.Equal(-1234, parsed.Metadata);
    }

    [Fact]
    public void Protocol_CanBeChangedBeforeWriting()
    {
        EmoteBubble bubble = Wire.Read<EmoteBubble>([42, 0, 0, 0, 1, 7, 0, 0x68, 0x01, 9]);

        bubble.Protocol = ProtocolVersions.V146;

        Assert.Equal([42, 0, 0, 0, 1, 7, 0x68, 0x01, 9], Wire.Write(bubble));
    }

    private static void AssertReads(byte[] payload, bool protocol329, EmoteBubbleAnchorType anchorType, int anchor, byte emote)
    {
        EmoteBubble parsed = Wire.Read<EmoteBubble>(payload);

        Assert.Equal(protocol329, !ProtocolVersions.IsPre146(parsed.Protocol));
        Assert.Equal(42, parsed.BubbleId);
        Assert.Equal(anchorType, parsed.AnchorType);
        Assert.Equal(anchor, parsed.AnchorMeta);
        Assert.Equal(360, parsed.LifeTime);
        Assert.Equal(emote, parsed.EmoteId);
        Assert.False(parsed.HasMetadata);
        Assert.Equal(payload, Wire.Write(parsed));
    }
}
