using System.Buffers;
using System.Buffers.Binary;

namespace Spectre.Packets.Tests;

/// <summary>Payloads without the frame header, and frames with a made-up payload.</summary>
internal static class Wire
{
    public static byte[] Write(ISpanPacket packet)
    {
        var buffer = new ArrayBufferWriter<byte>();
        var writer = new PacketWriter(buffer);
        packet.Serialize(ref writer);
        return buffer.WrittenSpan.ToArray();
    }

    public static T Read<T>(ReadOnlySpan<byte> payload) where T : ISpanPacket, new()
    {
        var packet = new T();
        var reader = new PacketReader(payload);
        packet.Deserialize(ref reader);
        reader.EnsureFullyConsumed();
        return packet;
    }

    public static T RoundTrip<T>(T packet) where T : ISpanPacket, new() => Read<T>(Write(packet));

    public static byte[] Frame(byte id, int payloadLength)
    {
        byte[] frame = new byte[RawPacket.HeaderSize + payloadLength];
        BinaryPrimitives.WriteUInt16LittleEndian(frame, (ushort)frame.Length);
        frame[2] = id;
        for (int i = 0; i < payloadLength; i++)
            frame[RawPacket.HeaderSize + i] = (byte)(id + i * 31);

        return frame;
    }
}
