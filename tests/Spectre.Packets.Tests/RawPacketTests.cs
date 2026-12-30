using System.Buffers;
using Xunit;

namespace Spectre.Packets.Tests;

public sealed class RawPacketTests
{
    [Fact]
    public void Frame_IsLengthIdPayload()
    {
        using var packet = new RawPacket(42, [1, 2, 3]);

        Assert.Equal(42, packet.Id);
        Assert.Equal(3, packet.PayloadLength);
        Assert.Equal(6, packet.TotalLength);
        Assert.Equal([1, 2, 3], packet.PayloadSpan.ToArray());
        Assert.Equal([6, 0, 42, 1, 2, 3], packet.ToBytes());

        var writer = new ArrayBufferWriter<byte>();
        packet.CopyTo(writer);
        Assert.Equal(packet.ToBytes(), writer.WrittenSpan.ToArray());
    }

    [Fact]
    public void Payload_HasToFitIntoAFrame()
    {
        int longest = ushort.MaxValue - RawPacket.HeaderSize;

        Assert.Equal(ushort.MaxValue, new RawPacket(1, new byte[longest]).TotalLength);
        Assert.Throws<ArgumentException>(() => new RawPacket(1, new byte[longest + 1]));
    }

    [Fact]
    public void Parse_ReturnsNullForAnUnknownId()
    {
        using var unknown = new RawPacket(0, [1]);

        Assert.Null(unknown.Parse());
        Assert.Throws<InvalidDataException>(() => unknown.ParseStrict());
    }

    [Fact]
    public async Task ReusedPacket_KeepsNothingOfThePreviousOne()
    {
        byte[] first = Wire.Frame(10, 32);
        byte[] second = Wire.Frame(20, 8);
        using var stream = new PacketStream(new MemoryStream([.. first, .. second]));

        RawPacket previous = (await stream.ReadAsync())!;
        Assert.Equal(first, previous.ToBytes());
        previous.Dispose();

        using RawPacket next = (await stream.ReadAsync())!;
        Assert.Equal(20, next.Id);
        Assert.Equal(second, next.ToBytes());
    }

    [Fact]
    public async Task Dispose_FromTwoThreads_ReleasesThePacketOnce()
    {
        for (int i = 0; i < 1000; i++)
        {
            RawPacket packet = await ReadFrame(Wire.Frame(42, 16));

            using var barrier = new Barrier(2);
            void DisposeTogether()
            {
                barrier.SignalAndWait();
                packet.Dispose();
            }

            await Task.WhenAll(Task.Run(DisposeTogether), Task.Run(DisposeTogether));

            // Released twice, the same object would come back for both of these.
            using RawPacket a = await ReadFrame(Wire.Frame(1, 4));
            using RawPacket b = await ReadFrame(Wire.Frame(2, 4));
            Assert.NotSame(a, b);
            Assert.Equal(1, a.Id);
            Assert.Equal(2, b.Id);
        }
    }

    private static async Task<RawPacket> ReadFrame(byte[] frame)
    {
        using var stream = new PacketStream(new MemoryStream(frame));
        return (await stream.ReadAsync())!;
    }
}
