using System.Buffers;
using Spectre.Packets.Connection;
using Spectre.Packets.Modules;
using Xunit;

namespace Spectre.Packets.Tests;

public sealed class PacketStreamTests
{
    // The second packet is larger than the read buffer.
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(5000)]
    [InlineData(100_000)]
    public async Task Read_PacketsInPieces_ComeOutWholeAndInOrder(int fragmentSize)
    {
        byte[][] frames = [Wire.Frame(1, 10), Wire.Frame(2, 20_000), Wire.Frame(3, 0), Wire.Frame(4, 100)];
        using var stream = new PacketStream(new FragmentedReadStream([.. frames.SelectMany(frame => frame)], fragmentSize));

        foreach (byte[] frame in frames)
        {
            using RawPacket? packet = await stream.ReadAsync();
            Assert.Equal(frame, packet?.ToBytes());
        }

        Assert.Null(await stream.ReadAsync());
    }

    [Fact]
    public async Task Read_EndInsideAPacket_ReturnsNull()
    {
        using var stream = new PacketStream(new MemoryStream(Wire.Frame(1, 10)[..^1]));

        Assert.Null(await stream.ReadAsync());
    }

    [Fact]
    public async Task Read_Cancelled_ReturnsNull()
    {
        using var source = new GatedReadStream(Wire.Frame(1, 30), firstChunk: RawPacket.HeaderSize);
        using var stream = new PacketStream(source);
        using var cancellation = new CancellationTokenSource();
        Task<RawPacket?> read = stream.ReadAsync(cancellation.Token).AsTask();

        await source.ReadReached;
        await cancellation.CancelAsync();

        Assert.Null(await read);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    public async Task Read_LengthBelowTheHeader_Throws(byte length)
    {
        using var stream = new PacketStream(new MemoryStream([length, 0, 13]));

        await Assert.ThrowsAsync<InvalidDataException>(async () => await stream.ReadAsync());
    }

    [Fact]
    public async Task Read_LengthAboveTheLimit_Throws()
    {
        using var stream = new PacketStream(new MemoryStream(Wire.Frame(1, 5)), maxPacketSize: RawPacket.HeaderSize + 4);

        await Assert.ThrowsAsync<InvalidDataException>(async () => await stream.ReadAsync());
    }

    [Fact]
    public async Task Dispose_DuringARead_LetsTheReadFinish()
    {
        byte[] frame = Wire.Frame(1, 30);
        using var source = new GatedReadStream(frame, firstChunk: RawPacket.HeaderSize);
        var stream = new PacketStream(source);
        Task<RawPacket?> read = stream.ReadAsync().AsTask();

        await source.ReadReached;
        stream.Dispose();

        // Had Dispose already returned the read buffer, this would be the same array.
        byte[] rented = ArrayPool<byte>.Shared.Rent(8192);
        Array.Fill(rented, (byte)0xEE);
        source.Release();

        using RawPacket? packet = await read;
        Assert.Equal(frame, packet?.ToBytes());
        Assert.All(rented, value => Assert.Equal(0xEE, value));
        ArrayPool<byte>.Shared.Return(rented);
    }

    [Fact]
    public async Task Dispose_RacingARead_NeverCorruptsThePacket()
    {
        byte[] frame = Wire.Frame(1, 30);
        for (int i = 0; i < 1000; i++)
        {
            using var source = new GatedReadStream(frame, firstChunk: RawPacket.HeaderSize);
            var stream = new PacketStream(source);
            Task<RawPacket?> read = stream.ReadAsync().AsTask();
            await source.ReadReached;

            await Task.WhenAll(Task.Run(stream.Dispose), Task.Run(source.Release));

            using RawPacket? packet = await read;
            if (packet is not null)
                Assert.Equal(frame, packet.ToBytes());
        }
    }

    [Fact]
    public async Task Write_SendsWholeFrames()
    {
        // 40,000 bytes, so the buffer inside has to grow.
        var packet = new LoadNetModulePacket { ModuleId = 999, RawPayload = Wire.Frame(1, 40_000) };
        byte[] frame = PacketRegistry.Write(packet);
        using var target = new MemoryStream();
        using var stream = new PacketStream(target);

        await stream.WriteAsync(packet);
        await stream.WriteAsync(new RawPacket(packet.Id, frame.AsSpan(RawPacket.HeaderSize)));

        Assert.Equal([.. frame, .. frame], target.ToArray());
    }

    [Fact]
    public async Task HasBufferedData_TellsWhetherMoreWasReadThanReturned()
    {
        byte[] frame = PacketRegistry.Write(new Ping());
        using var stream = new PacketStream(new MemoryStream([.. frame, .. frame]));
        Assert.False(stream.HasBufferedData);

        (await stream.ReadAsync())!.Dispose();
        Assert.True(stream.HasBufferedData);

        (await stream.ReadAsync())!.Dispose();
        Assert.False(stream.HasBufferedData);
    }
}
