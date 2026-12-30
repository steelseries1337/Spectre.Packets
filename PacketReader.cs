using System.Buffers.Binary;
using System.Text;

namespace Spectre.Packets;

public ref struct PacketReader
{
    private static readonly UTF8Encoding Utf8 = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

    private readonly ReadOnlySpan<byte> _buffer;
    private int _position;

    public PacketReader(ReadOnlySpan<byte> buffer)
    {
        _buffer = buffer;
        _position = 0;
    }

    public readonly int ConsumedCount => _position;

    public readonly int RemainingCount => _buffer.Length - _position;

    public readonly bool End => _position == _buffer.Length;

    public readonly ReadOnlySpan<byte> RemainingSpan => _buffer[_position..];

    public void EnsureFullyConsumed(string? message = null)
    {
        if (!End)
            throw new InvalidDataException(message ?? $"Packet payload has {RemainingCount} unread byte(s).");
    }

    public bool TryReadByte(out byte value)
    {
        if (RemainingCount < 1)
        {
            value = 0;
            return false;
        }

        value = _buffer[_position++];
        return true;
    }

    public bool TryReadSByte(out sbyte value)
    {
        if (!TryReadByte(out byte raw))
        {
            value = 0;
            return false;
        }

        value = unchecked((sbyte)raw);
        return true;
    }

    public byte ReadByte()
    {
        EnsureAvailable(1);
        return _buffer[_position++];
    }

    public sbyte ReadSByte() => unchecked((sbyte)ReadByte());

    public bool ReadBoolean() => ReadByte() != 0;

    public short ReadInt16() => BinaryPrimitives.ReadInt16LittleEndian(ReadBytes(2));

    public ushort ReadUInt16() => BinaryPrimitives.ReadUInt16LittleEndian(ReadBytes(2));

    public int ReadInt32() => BinaryPrimitives.ReadInt32LittleEndian(ReadBytes(4));

    public uint ReadUInt32() => BinaryPrimitives.ReadUInt32LittleEndian(ReadBytes(4));

    public long ReadInt64() => BinaryPrimitives.ReadInt64LittleEndian(ReadBytes(8));

    public ulong ReadUInt64() => BinaryPrimitives.ReadUInt64LittleEndian(ReadBytes(8));

    public float ReadSingle() => BitConverter.Int32BitsToSingle(ReadInt32());

    public Guid ReadGuid() => new(ReadBytes(16));

    public int Read7BitEncodedInt()
    {
        uint result = 0;

        for (int shift = 0; shift < 28; shift += 7)
        {
            byte value = ReadByte();
            result |= (uint)(value & 0x7F) << shift;

            if ((value & 0x80) == 0)
                return (int)result;
        }

        byte finalByte = ReadByte();
        if (finalByte > 0x0F)
            throw new FormatException("Too many bytes in 7-bit encoded integer.");

        result |= (uint)finalByte << 28;
        return (int)result;
    }

    /// <summary>Throws on invalid UTF-8, which the game itself reads as replacement characters.</summary>
    public string ReadString()
    {
        int byteCount = Read7BitEncodedInt();
        if (byteCount < 0)
            throw new InvalidDataException("Negative string length is not allowed.");

        if (byteCount == 0)
            return string.Empty;

        return Utf8.GetString(ReadBytes(byteCount));
    }

    /// <summary>Returns false when no valid string follows. The position is of no use then.</summary>
    internal bool TryReadString(out string value)
    {
        value = string.Empty;

        int byteCount = 0;
        for (int shift = 0; ; shift += 7)
        {
            if (!TryReadByte(out byte part) || (shift == 28 && part > 0x0F))
                return false;

            byteCount |= (part & 0x7F) << shift;
            if (part < 0x80)
                break;
        }

        if (byteCount < 0 || byteCount > RemainingCount)
            return false;

        ReadOnlySpan<byte> bytes = ReadBytes(byteCount);
        if (!System.Text.Unicode.Utf8.IsValid(bytes))
            return false;

        value = Utf8.GetString(bytes);
        return true;
    }

    public int ReadString(Span<char> destination)
    {
        int byteCount = Read7BitEncodedInt();
        if (byteCount < 0)
            throw new InvalidDataException("Negative string length is not allowed.");

        if (byteCount == 0)
            return 0;

        return Utf8.GetChars(ReadBytes(byteCount), destination);
    }

    public ReadOnlySpan<byte> ReadBytes(int count)
    {
        if (count < 0)
            throw new ArgumentOutOfRangeException(nameof(count));

        EnsureAvailable(count);

        ReadOnlySpan<byte> slice = _buffer.Slice(_position, count);
        _position += count;
        return slice;
    }

    public byte[] ReadBytesToArray(int count) => ReadBytes(count).ToArray();

    public ReadOnlySpan<byte> ReadRemainingSpan()
    {
        ReadOnlySpan<byte> slice = RemainingSpan;
        _position = _buffer.Length;
        return slice;
    }

    public byte[] ReadRemainingBytes() => ReadRemainingSpan().ToArray();

    private readonly void EnsureAvailable(int count)
    {
        if (RemainingCount < count)
            throw new EndOfStreamException(
                $"Packet payload ended early. Needed {count} byte(s), remaining {RemainingCount}.");
    }
}
