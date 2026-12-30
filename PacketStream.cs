using System.Buffers;
using System.Buffers.Binary;
using Spectre.Packets.Internal;

namespace Spectre.Packets;

/// <summary>
/// Cuts a stream into packets. One read at a time; <see cref="Dispose"/> may come from any thread
/// and leaves the underlying stream open.
/// </summary>
public sealed class PacketStream : IDisposable
{
    private const int HeaderSize = RawPacket.HeaderSize;
    private const int ReadBufferSize = 8192;

    private readonly Stream _stream;
    private byte[]? _readBuffer;
    private int _readOffset;
    private int _readCount;
    private int _readBufferUsers;
    private int _disposed;

    private enum BufferedForward
    {
        Incomplete,
        Forwarded,
        Disposed
    }

    /// <summary>
    /// A frame longer than <paramref name="maxPacketSize"/>, header included, throws <see cref="InvalidDataException"/>.
    /// </summary>
    public PacketStream(Stream stream, int maxPacketSize = ushort.MaxValue)
    {
        _stream = stream ?? throw new ArgumentNullException(nameof(stream));

        if (maxPacketSize is < HeaderSize or > ushort.MaxValue)
        {
            throw new ArgumentOutOfRangeException(
                nameof(maxPacketSize),
                $"Max packet size must be in range [{HeaderSize}..{ushort.MaxValue}].");
        }

        MaxPacketSize = maxPacketSize;
    }

    public int MaxPacketSize { get; }

    /// <summary>True when bytes of the next packets have already been taken from the underlying stream.</summary>
    public bool HasBufferedData => _readOffset < _readCount;

    /// <summary>
    /// Returns null when the stream ends, even inside a packet, and when the read is cancelled.
    /// A cancelled read can leave the stream inside a packet, so do not read on after it.
    /// </summary>
    public async ValueTask<RawPacket?> ReadAsync(CancellationToken ct = default)
    {
        // A read that has to wait allocates once per async method, so all of it stays in this one.
        byte[]? frame = null;
        try
        {
            if (!EnterReadBuffer())
                return null;

            byte[] readBuffer = _readBuffer ??= ArrayPool<byte>.Shared.Rent(ReadBufferSize);
            while (_readCount - _readOffset < HeaderSize)
            {
                MoveBufferedToFront(readBuffer);
                int read = await _stream.ReadAsync(readBuffer.AsMemory(_readCount), ct).ConfigureAwait(false);
                if (read == 0)
                    return null;

                _readCount += read;
            }

            int length = ReadLength(readBuffer.AsSpan(_readOffset));
            frame = ArrayPool<byte>.Shared.Rent(length);
            int filled = TakeBuffered(readBuffer, frame.AsSpan(0, length));

            while (filled < length)
            {
                // A long rest goes straight into the frame, a short one may bring the next packets along.
                bool direct = length - filled >= readBuffer.Length;
                Memory<byte> target = direct ? frame.AsMemory(filled, length - filled) : readBuffer;
                int read = await _stream.ReadAsync(target, ct).ConfigureAwait(false);
                if (read == 0)
                    return null;

                if (!direct)
                {
                    _readCount = read;
                    read = TakeBuffered(readBuffer, frame.AsSpan(filled, length - filled));
                }

                filled += read;
            }

            RawPacket packet = RawPacket.FromRentedFrame(frame, length);
            frame = null;
            return packet;
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            return null;
        }
        finally
        {
            if (frame is not null)
                ArrayPool<byte>.Shared.Return(frame);

            LeaveReadBuffer();
        }
    }

    public Task WriteAsync(RawPacket packet, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(packet);
        return packet.WriteAsync(_stream, ct).AsTask();
    }

    public async Task WriteAsync(IPacket packet, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(packet);

        using var buffer = new PooledByteBufferWriter();
        PacketRegistry.WriteFrame(packet, buffer);
        await _stream.WriteAsync(buffer.WrittenMemory, ct).ConfigureAwait(false);
    }

    /// <summary>Copies the next packet without parsing it. Returns false where <see cref="ReadAsync"/> returns null.</summary>
    public async Task<bool> ForwardNextAsync(Stream target, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(target);

        BufferedForward buffered = await ForwardBufferedAsync(target, ct).ConfigureAwait(false);
        if (buffered != BufferedForward.Incomplete)
            return buffered == BufferedForward.Forwarded;

        using RawPacket? packet = await ReadAsync(ct).ConfigureAwait(false);
        if (packet is null)
            return false;

        await packet.WriteAsync(target, ct).ConfigureAwait(false);
        return true;
    }

    /// <inheritdoc cref="ForwardNextAsync(Stream, CancellationToken)"/>
    public async Task<bool> ForwardNextAsync(IBufferWriter<byte> target, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(target);

        BufferedForward buffered = ForwardBuffered(target);
        if (buffered != BufferedForward.Incomplete)
            return buffered == BufferedForward.Forwarded;

        using RawPacket? packet = await ReadAsync(ct).ConfigureAwait(false);
        packet?.CopyTo(target);
        return packet is not null;
    }

    public static async Task ForwardAsync(RawPacket packet, Stream target, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(packet);
        await packet.WriteAsync(target, ct).ConfigureAwait(false);
    }

    public static void Forward(RawPacket packet, IBufferWriter<byte> target)
    {
        ArgumentNullException.ThrowIfNull(packet);
        packet.CopyTo(target);
    }

    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) == 0 && Volatile.Read(ref _readBufferUsers) == 0)
            ReturnReadBuffer();
    }

    // The buffered paths send a frame straight from the read buffer: one read usually brings several.
    private async ValueTask<BufferedForward> ForwardBufferedAsync(Stream target, CancellationToken ct)
    {
        try
        {
            if (!EnterReadBuffer())
                return BufferedForward.Disposed;

            if (!TryTakeBufferedFrame(out ReadOnlyMemory<byte> frame))
                return BufferedForward.Incomplete;

            await target.WriteAsync(frame, ct).ConfigureAwait(false);
            return BufferedForward.Forwarded;
        }
        finally
        {
            LeaveReadBuffer();
        }
    }

    private BufferedForward ForwardBuffered(IBufferWriter<byte> target)
    {
        try
        {
            if (!EnterReadBuffer())
                return BufferedForward.Disposed;

            if (!TryTakeBufferedFrame(out ReadOnlyMemory<byte> frame))
                return BufferedForward.Incomplete;

            target.Write(frame.Span);
            return BufferedForward.Forwarded;
        }
        finally
        {
            LeaveReadBuffer();
        }
    }

    private bool TryTakeBufferedFrame(out ReadOnlyMemory<byte> frame)
    {
        frame = default;

        int buffered = _readCount - _readOffset;
        if (_readBuffer is null || buffered < HeaderSize)
            return false;

        int length = ReadLength(_readBuffer.AsSpan(_readOffset));
        if (buffered < length)
            return false;

        frame = _readBuffer.AsMemory(_readOffset, length);
        Consume(length);
        return true;
    }

    private int TakeBuffered(byte[] readBuffer, Span<byte> target)
    {
        int count = Math.Min(_readCount - _readOffset, target.Length);
        readBuffer.AsSpan(_readOffset, count).CopyTo(target);
        Consume(count);
        return count;
    }

    private void MoveBufferedToFront(byte[] readBuffer)
    {
        int count = _readCount - _readOffset;
        readBuffer.AsSpan(_readOffset, count).CopyTo(readBuffer);
        _readOffset = 0;
        _readCount = count;
    }

    private int ReadLength(ReadOnlySpan<byte> header)
    {
        int length = BinaryPrimitives.ReadUInt16LittleEndian(header);
        if (length < HeaderSize || length > MaxPacketSize)
        {
            throw new InvalidDataException(
                $"Invalid packet length {length}. Allowed range: [{HeaderSize}..{MaxPacketSize}].");
        }

        return length;
    }

    private void Consume(int count)
    {
        _readOffset += count;
        if (_readOffset == _readCount)
        {
            _readOffset = 0;
            _readCount = 0;
        }
    }

    // Dispose may come while the read buffer is in use, so whoever leaves last returns it to the pool.
    private bool EnterReadBuffer()
    {
        Interlocked.Increment(ref _readBufferUsers);
        return Volatile.Read(ref _disposed) == 0;
    }

    private void LeaveReadBuffer()
    {
        if (Interlocked.Decrement(ref _readBufferUsers) == 0 && Volatile.Read(ref _disposed) != 0)
            ReturnReadBuffer();
    }

    private void ReturnReadBuffer()
    {
        byte[]? buffer = Interlocked.Exchange(ref _readBuffer, null);
        if (buffer is null)
            return;

        _readOffset = 0;
        _readCount = 0;
        ArrayPool<byte>.Shared.Return(buffer);
    }
}
