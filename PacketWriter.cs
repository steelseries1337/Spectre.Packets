using System.Buffers;
using System.Buffers.Binary;
using System.Text;

namespace Spectre.Packets;

public ref struct PacketWriter
{
    private const int Max7BitEncodedLength = 5;

    private static readonly UTF8Encoding Utf8 = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

    private readonly IBufferWriter<byte> _writer;

    public PacketWriter(IBufferWriter<byte> writer)
    {
        _writer = writer ?? throw new ArgumentNullException(nameof(writer));
    }

    public void WriteByte(byte value)
    {
        Span<byte> span = _writer.GetSpan(1);
        span[0] = value;
        _writer.Advance(1);
    }

    public void WriteSByte(sbyte value) => WriteByte(unchecked((byte)value));

    public void WriteBoolean(bool value) => WriteByte(value ? (byte)1 : (byte)0);

    public void WriteInt16(short value)
    {
        Span<byte> span = _writer.GetSpan(sizeof(short));
        BinaryPrimitives.WriteInt16LittleEndian(span, value);
        _writer.Advance(sizeof(short));
    }

    public void WriteUInt16(ushort value)
    {
        Span<byte> span = _writer.GetSpan(sizeof(ushort));
        BinaryPrimitives.WriteUInt16LittleEndian(span, value);
        _writer.Advance(sizeof(ushort));
    }

    public void WriteInt32(int value)
    {
        Span<byte> span = _writer.GetSpan(sizeof(int));
        BinaryPrimitives.WriteInt32LittleEndian(span, value);
        _writer.Advance(sizeof(int));
    }

    public void WriteUInt32(uint value)
    {
        Span<byte> span = _writer.GetSpan(sizeof(uint));
        BinaryPrimitives.WriteUInt32LittleEndian(span, value);
        _writer.Advance(sizeof(uint));
    }

    public void WriteInt64(long value)
    {
        Span<byte> span = _writer.GetSpan(sizeof(long));
        BinaryPrimitives.WriteInt64LittleEndian(span, value);
        _writer.Advance(sizeof(long));
    }

    public void WriteUInt64(ulong value)
    {
        Span<byte> span = _writer.GetSpan(sizeof(ulong));
        BinaryPrimitives.WriteUInt64LittleEndian(span, value);
        _writer.Advance(sizeof(ulong));
    }

    public void WriteSingle(float value) => WriteInt32(BitConverter.SingleToInt32Bits(value));

    public void WriteGuid(Guid value)
    {
        Span<byte> span = _writer.GetSpan(16);
        if (!value.TryWriteBytes(span[..16]))
            throw new InvalidOperationException("Unable to write Guid bytes.");

        _writer.Advance(16);
    }

    public void Write7BitEncodedInt(int value)
    {
        Span<byte> span = _writer.GetSpan(Max7BitEncodedLength);
        int written = 0;

        uint current = unchecked((uint)value);
        while (current > 0x7F)
        {
            span[written++] = (byte)(current | 0x80);
            current >>= 7;
        }

        span[written++] = (byte)current;
        _writer.Advance(written);
    }

    public void WriteString(string? value)
    {
        string text = value ?? string.Empty;
        int byteCount = Utf8.GetByteCount(text);
        Write7BitEncodedInt(byteCount);

        if (byteCount == 0)
            return;

        Span<byte> span = _writer.GetSpan(byteCount)[..byteCount];
        int written = Utf8.GetBytes(text.AsSpan(), span);
        _writer.Advance(written);
    }

    public void WriteBytes(scoped ReadOnlySpan<byte> value) => _writer.Write(value);
}
