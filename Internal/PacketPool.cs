using System.Collections.Concurrent;

namespace Spectre.Packets.Internal;

internal sealed class PacketPool
{
    private const int Capacity = 256;

    // ConcurrentStack and ConcurrentBag allocate on every return, a queue reuses its segments.
    private readonly ConcurrentQueue<IPacket> _packets = new();
    private readonly Func<IPacket> _factory;
    private int _count;

    public PacketPool(Func<IPacket> factory) => _factory = factory;

    public IPacket Rent()
    {
        if (!_packets.TryDequeue(out IPacket? packet))
            return _factory();

        Interlocked.Decrement(ref _count);
        return packet;
    }

    public void Return(IPacket packet)
    {
        packet.Reset();

        if (Interlocked.Increment(ref _count) <= Capacity)
            _packets.Enqueue(packet);
        else
            Interlocked.Decrement(ref _count);
    }
}
