using System.Diagnostics;
using Spectre.Packets.Npc;
using Spectre.Packets.Player;

namespace Spectre.Packets.PerfHarness;

internal static class Program
{
    private const int BatchSize = 64;

    private static void Main(string[] args)
    {
        int iterations = args.Length > 0 && int.TryParse(args[0], out int parsed) ? parsed : 1_000_000;

        Console.WriteLine($"{"",-32}{"ns/packet",12}{"bytes/packet",14}");
        Run("PlayerUpdate", CreatePlayerUpdate(), iterations);
        Run("NpcUpdate", CreateNpcUpdate(), iterations);
    }

    private static void Run(string name, IPacket packet, int iterations)
    {
        byte[] frame = PacketRegistry.Write(packet);
        byte[] batch = [.. Enumerable.Repeat(frame, BatchSize).SelectMany(bytes => bytes)];
        using var raw = new RawPacket(packet.Id, frame.AsSpan(RawPacket.HeaderSize));

        Measure($"{name}: write", iterations, 1, () => PacketRegistry.Write(packet));
        Measure($"{name}: parse", iterations, 1, () => PacketRegistry.Return(raw.ParseStrict()));
        Measure($"{name}: read from a stream", iterations / BatchSize, BatchSize, () => ReadAll(batch));
        Measure($"{name}: forward", iterations / BatchSize, BatchSize, () => ForwardAll(batch));
    }

    private static void Measure(string name, int runs, int packetsPerRun, Action action)
    {
        // The first runs only make the runtime compile the code.
        for (int i = 0; i < Math.Min(runs, 10_000); i++)
            action();

        long allocated = GC.GetAllocatedBytesForCurrentThread();
        long started = Stopwatch.GetTimestamp();
        for (int i = 0; i < runs; i++)
            action();

        double packets = (double)runs * packetsPerRun;
        double nanoseconds = Stopwatch.GetElapsedTime(started).TotalNanoseconds / packets;
        allocated = GC.GetAllocatedBytesForCurrentThread() - allocated;
        Console.WriteLine($"{name,-32}{nanoseconds,12:N1}{allocated / packets,14:N1}");
    }

    private static void ReadAll(byte[] batch)
    {
        using var stream = new PacketStream(new MemoryStream(batch, writable: false));
        while (stream.ReadAsync().GetAwaiter().GetResult() is { } packet)
            packet.Dispose();
    }

    private static void ForwardAll(byte[] batch)
    {
        using var stream = new PacketStream(new MemoryStream(batch, writable: false));
        while (stream.ForwardNextAsync(Stream.Null).GetAwaiter().GetResult())
        {
        }
    }

    private static PlayerUpdate CreatePlayerUpdate() => new()
    {
        PlayerSlot = 7,
        ControlRight = true,
        ControlUseItem = true,
        Direction = 1,
        HasVelocity = true,
        MountActive = true,
        MountType = 14,
        SelectedItem = 11,
        PositionX = 120.5f,
        PositionY = 855.25f,
        VelocityX = 1.75f,
        VelocityY = -0.5f
    };

    private static NpcUpdate CreateNpcUpdate() => new()
    {
        NpcIndex = 42,
        PositionX = 100.5f,
        PositionY = 80.25f,
        VelocityX = 1.5f,
        VelocityY = -2.75f,
        Target = 7,
        NpcNetId = 3,
        Life = 45,
        HasAi = { [0] = true },
        Ai = { [0] = 1.25f }
    };
}
