using Spectre.Packets.Internal;

namespace Spectre.Packets.Connection;

/// <summary>A tile section in a pooled buffer. Nothing taken from it may be used after <see cref="Dispose"/>.</summary>
public readonly ref struct InflatedSection
{
    private readonly PooledByteBufferWriter _buffer;

    internal InflatedSection(PooledByteBufferWriter buffer) => _buffer = buffer;

    public Span<byte> Span => _buffer.WrittenSpan;

    public BinaryReader OpenReader() => new(_buffer.OpenRead());

    public void Dispose() => _buffer.Dispose();
}
