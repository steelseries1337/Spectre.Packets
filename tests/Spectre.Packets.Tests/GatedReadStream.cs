namespace Spectre.Packets.Tests;

/// <summary>Returns the first chunk at once and holds back the rest until <see cref="Release"/>.</summary>
internal sealed class GatedReadStream(byte[] data, int firstChunk) : MemoryStream(data, writable: false)
{
    private readonly TaskCompletionSource _readReached = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly TaskCompletionSource _released = new(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <summary>Completes when a reader waits for the part that is held back.</summary>
    public Task ReadReached => _readReached.Task;

    public void Release() => _released.TrySetResult();

    public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
    {
        if (Position == 0)
            return await base.ReadAsync(buffer[..firstChunk], cancellationToken);

        _readReached.TrySetResult();
        await _released.Task.WaitAsync(cancellationToken);
        return await base.ReadAsync(buffer, cancellationToken);
    }
}
