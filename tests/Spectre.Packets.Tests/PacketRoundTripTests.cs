using System.Buffers;
using Spectre.Packets.Modules;
using Xunit;

namespace Spectre.Packets.Tests;

public sealed class PacketRoundTripTests
{
    [Fact]
    public void Samples_SurviveAWriteAndARead()
    {
        foreach (PacketBase packet in SamplePackets.All())
        {
            byte[] frame = PacketRegistry.Write(packet);

            Assert.Equal(frame.Length, BitConverter.ToUInt16(frame, 0));
            Assert.Equal(packet.Id, frame[2]);
            Assert.Equal(Wire.Write(packet), frame[RawPacket.HeaderSize..]);

            IPacket parsed = PacketRegistry.ParseStrict(packet.Id, frame.AsSpan(RawPacket.HeaderSize));
            Assert.IsType(packet.GetType(), parsed);
            Assert.Equal(frame, PacketRegistry.Write(parsed));
        }
    }

    [Fact]
    public void WriteOverloads_ProduceTheSameFrame()
    {
        // 40,000 bytes, so the buffer inside has to grow.
        var packet = new LoadNetModulePacket { ModuleId = 999, RawPayload = Wire.Frame(1, 40_000) };
        byte[] frame = PacketRegistry.Write(packet);
        Assert.Equal([0xE7, 0x03, .. packet.RawPayload], frame[RawPacket.HeaderSize..]);

        var writer = new ArrayBufferWriter<byte>();
        PacketRegistry.Write(packet, writer);
        Assert.Equal(frame, writer.WrittenSpan.ToArray());

        byte[] rented = PacketRegistry.WriteToRentedBuffer(packet, out int length);
        Assert.Equal(frame, rented[..length]);
        ArrayPool<byte>.Shared.Return(rented);
    }
}
