namespace Spectre.Packets.Tests;

/// <summary>Returns at most <c>fragmentSize</c> bytes per read, like a slow connection.</summary>
internal sealed class FragmentedReadStream(byte[] data, int fragmentSize) : MemoryStream(data, writable: false)
{
    public override int Read(byte[] buffer, int offset, int count)
        => base.Read(buffer, offset, Math.Min(count, fragmentSize));

    public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        => base.ReadAsync(buffer[..Math.Min(buffer.Length, fragmentSize)], cancellationToken);
}
