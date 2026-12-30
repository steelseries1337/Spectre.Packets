using System.Text;
using Xunit;

namespace Spectre.Packets.Tests;

/// <summary>The BinaryReader and BinaryWriter overloads must agree with the span ones, for every packet.</summary>
public sealed class StreamOverloadTests
{
    public static TheoryData<byte> RegisteredIds => [.. PacketRegistry.RegisteredIds];

    [Theory]
    [MemberData(nameof(RegisteredIds))]
    public void BothOverloads_ReadAndWriteTheSame(byte id)
    {
        List<byte[]> payloads = PayloadSamples.For(id);
        Assert.NotEmpty(payloads);

        foreach (byte[] payload in payloads)
        {
            var bySpan = (PacketBase)PacketRegistry.Create(id)!;
            var reader = new PacketReader(payload);
            bySpan.Deserialize(ref reader);

            var byStream = (PacketBase)PacketRegistry.Create(id)!;
            using var input = new MemoryStream(payload, writable: false);
            using var binaryReader = new BinaryReader(input, Encoding.UTF8);
            byStream.Deserialize(binaryReader);

            using var output = new MemoryStream();
            using var binaryWriter = new BinaryWriter(output, Encoding.UTF8);
            byStream.Serialize(binaryWriter);

            Assert.Equal(reader.ConsumedCount, input.Position);
            Assert.Equal(Wire.Write(bySpan), output.ToArray());
        }
    }

    [Fact]
    public void Read_StopsAtTheEndOfThePacket()
    {
        byte[] payload = Wire.Write(SamplePackets.NpcUpdate());
        using var stream = new MemoryStream([1, 2, .. payload, 3, 4], writable: false);
        using var reader = new BinaryReader(stream);
        stream.Position = 2;

        var packet = new Npc.NpcUpdate();
        packet.Deserialize(reader);

        Assert.Equal(payload, Wire.Write(packet));
        Assert.Equal(3, reader.ReadByte());
    }
}
