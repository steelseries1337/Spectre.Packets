namespace Spectre.Packets.Internal;

internal static class BinaryInterop
{
    internal delegate void SpanWrite(ref PacketWriter writer);

    internal delegate void SpanRead(ref PacketReader reader);

    internal delegate T SpanRead<out T>(ref PacketReader reader);

    public static void Write(BinaryWriter target, SpanWrite write)
    {
        ArgumentNullException.ThrowIfNull(target);

        using var buffer = new PooledByteBufferWriter();
        var writer = new PacketWriter(buffer);
        write(ref writer);
        target.Write(buffer.WrittenSpan);
    }

    public static void Read(BinaryReader source, SpanRead read)
    {
        byte[] payload = ReadRemaining(source, out long start);
        var reader = new PacketReader(payload);
        read(ref reader);
        source.BaseStream.Position = start + reader.ConsumedCount;
    }

    public static T Read<T>(BinaryReader source, SpanRead<T> read)
    {
        byte[] payload = ReadRemaining(source, out long start);
        var reader = new PacketReader(payload);
        T value = read(ref reader);
        source.BaseStream.Position = start + reader.ConsumedCount;
        return value;
    }

    private static byte[] ReadRemaining(BinaryReader source, out long start)
    {
        ArgumentNullException.ThrowIfNull(source);

        Stream stream = source.BaseStream;
        if (!stream.CanSeek)
            throw new InvalidDataException("The packet stream must support seeking.");

        start = stream.Position;
        return source.ReadBytes(checked((int)(stream.Length - start)));
    }
}
