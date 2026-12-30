using System.Buffers;
using System.Buffers.Binary;
using System.Collections.Concurrent;

namespace Spectre.Packets;

/// <summary>
/// A frame that has not been parsed. Dispose packets that came from <see cref="PacketStream"/>:
/// the buffer and the object itself are reused, so nothing may be read from them afterwards.
/// </summary>
public sealed class RawPacket : IDisposable
{
    public const int HeaderSize = 3;

    private const int PoolCapacity = 4096;

    private static readonly byte[] EmptyFrame = [HeaderSize, 0, 0];
    private static readonly ConcurrentQueue<RawPacket> Pool = new();
    private static int PooledCount;

    private byte[] _frame;
    private int _length;
    private bool _isRented;
    private int _disposed;

    public RawPacket(byte id, byte[]? payload)
        : this(id, payload.AsSpan())
    {
    }

    public RawPacket(byte id, ReadOnlySpan<byte> payload)
    {
        _length = HeaderSize + payload.Length;
        if (_length > ushort.MaxValue)
            throw new ArgumentException($"A payload of {payload.Length} bytes does not fit into a frame.", nameof(payload));

        _frame = new byte[_length];
        BinaryPrimitives.WriteUInt16LittleEndian(_frame, (ushort)_length);
        _frame[2] = id;
        payload.CopyTo(_frame.AsSpan(HeaderSize));
    }

    private RawPacket()
    {
        _frame = EmptyFrame;
        _length = HeaderSize;
    }

    public byte Id => _frame[2];

    public int PayloadLength => _length - HeaderSize;

    public ushort TotalLength => (ushort)_length;

    public ReadOnlySpan<byte> PayloadSpan => _frame.AsSpan(HeaderSize, PayloadLength);

    /// <summary>Takes over a frame from the array pool. Its header must already be checked.</summary>
    internal static RawPacket FromRentedFrame(byte[] frame, int length)
    {
        if (Pool.TryDequeue(out RawPacket? packet))
            Interlocked.Decrement(ref PooledCount);
        else
            packet = new RawPacket();

        packet._frame = frame;
        packet._length = length;
        packet._isRented = true;
        packet._disposed = 0;
        return packet;
    }

    public Stream OpenPayloadStream()
        => new MemoryStream(_frame, HeaderSize, PayloadLength, writable: false, publiclyVisible: true);

    /// <summary>Returns null for an unknown id and throws when the payload does not parse.</summary>
    public IPacket? Parse()
    {
        IPacket? packet = PacketRegistry.Create(Id);
        if (packet is not null)
            PacketRegistry.Deserialize(packet, PayloadSpan, strict: false);

        return packet;
    }

    /// <inheritdoc cref="PacketRegistry.ParseStrict"/>
    public IPacket ParseStrict() => PacketRegistry.ParseStrict(Id, PayloadSpan);

    /// <summary>Returns the whole frame, header included.</summary>
    public byte[] ToBytes() => _frame.AsSpan(0, _length).ToArray();

    public void CopyTo(IBufferWriter<byte> writer)
    {
        ArgumentNullException.ThrowIfNull(writer);
        writer.Write(_frame.AsSpan(0, _length));
    }

    public ValueTask WriteAsync(Stream target, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(target);
        return target.WriteAsync(_frame.AsMemory(0, _length), ct);
    }

    public void Dispose()
    {
        // Two threads may dispose at once, and a buffer returned twice would end up in two packets.
        if (Interlocked.Exchange(ref _disposed, 1) != 0 || !_isRented)
            return;

        byte[] frame = _frame;
        _frame = EmptyFrame;
        _length = HeaderSize;
        _isRented = false;
        ArrayPool<byte>.Shared.Return(frame);

        if (Interlocked.Increment(ref PooledCount) <= PoolCapacity)
            Pool.Enqueue(this);
        else
            Interlocked.Decrement(ref PooledCount);
    }

    public override string ToString()
        => $"Packet(Id={Id}, Payload={PayloadLength} bytes, Total={TotalLength})";
}
