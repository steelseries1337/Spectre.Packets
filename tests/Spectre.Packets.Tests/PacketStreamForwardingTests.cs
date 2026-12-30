using System.Buffers;
using Xunit;

namespace Spectre.Packets.Tests;

/// <summary>Every case runs against both targets, a stream and a buffer writer.</summary>
public sealed class PacketStreamForwardingTests
{
    // The size of the read buffer in PacketStream. Longer frames take another path.
    private const int ReadBufferSize = 8192;

    [Theory]
    [InlineData(int.MaxValue)]
    [InlineData(3)]
    [InlineData(1)]
    public async Task Forward_CopiesEveryFrame(int fragmentSize)
    {
        byte[] frames =
        [
            .. Wire.Frame(1, 0),
            .. Wire.Frame(2, 5),
            .. Wire.Frame(3, 700),
            .. Wire.Frame(4, ReadBufferSize + 4000),
            .. Wire.Frame(5, 1),
            .. Wire.Frame(6, 0)
        ];

        await AssertForwards(frames, fragmentSize, expectedCount: 6, expected: frames);
    }

    [Fact]
    public async Task Forward_ManyFramesInOneRead_CopiesEveryFrame()
    {
        byte[] frames = [.. Enumerable.Range(0, 64).SelectMany(i => Wire.Frame((byte)i, i % 17))];
        Assert.True(frames.Length < ReadBufferSize);

        await AssertForwards(frames, fragmentSize: int.MaxValue, expectedCount: 64, expected: frames);
    }

    [Theory]
    [InlineData(int.MaxValue)]
    [InlineData(2)]
    public async Task Forward_TruncatedLastFrame_IsDropped(int fragmentSize)
    {
        byte[] whole = [.. Wire.Frame(31, 40), .. Wire.Frame(32, 0)];
        byte[] source = [.. whole, .. Wire.Frame(33, 100)[..^13]];

        await AssertForwards(source, fragmentSize, expectedCount: 2, expected: whole);
    }

    [Theory]
    [InlineData(new byte[] { 2, 0, 42, 0xFF, 0xFF }, int.MaxValue)]
    [InlineData(new byte[] { 2, 0, 42, 0xFF, 0xFF }, 1)]
    [InlineData(new byte[] { 17, 0, 42, 0xFF, 0xFF }, int.MaxValue)]
    [InlineData(new byte[] { 17, 0, 42, 0xFF, 0xFF }, 1)]
    public async Task Forward_BadLength_ThrowsAndWritesNothing(byte[] source, int fragmentSize)
    {
        using var target = new MemoryStream();
        using var toStream = new PacketStream(new FragmentedReadStream(source, fragmentSize), maxPacketSize: 16);
        await Assert.ThrowsAsync<InvalidDataException>(() => toStream.ForwardNextAsync(target));
        Assert.Equal(0, target.Length);

        var writer = new ArrayBufferWriter<byte>();
        using var toWriter = new PacketStream(new FragmentedReadStream(source, fragmentSize), maxPacketSize: 16);
        await Assert.ThrowsAsync<InvalidDataException>(() => toWriter.ForwardNextAsync(writer));
        Assert.Equal(0, writer.WrittenCount);
    }

    private static async Task AssertForwards(byte[] source, int fragmentSize, int expectedCount, byte[] expected)
    {
        using var target = new MemoryStream();
        using var toStream = new PacketStream(new FragmentedReadStream(source, fragmentSize));
        for (int i = 0; i < expectedCount; i++)
            Assert.True(await toStream.ForwardNextAsync(target));
        Assert.False(await toStream.ForwardNextAsync(target));
        Assert.False(await toStream.ForwardNextAsync(target));
        Assert.Equal(expected, target.ToArray());

        var writer = new ArrayBufferWriter<byte>();
        using var toWriter = new PacketStream(new FragmentedReadStream(source, fragmentSize));
        for (int i = 0; i < expectedCount; i++)
            Assert.True(await toWriter.ForwardNextAsync(writer));
        Assert.False(await toWriter.ForwardNextAsync(writer));
        Assert.Equal(expected, writer.WrittenSpan.ToArray());
    }
}
