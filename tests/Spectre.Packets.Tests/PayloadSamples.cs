namespace Spectre.Packets.Tests;

/// <summary>Payloads the packet with a given id can read.</summary>
internal static class PayloadSamples
{
    private const int RandomPayloads = 400;

    private static readonly ILookup<byte, byte[]> Samples = SamplePackets.All().ToLookup(packet => packet.Id, Wire.Write);

    public static List<byte[]> For(byte id)
    {
        List<byte[]> payloads = [.. Samples[id]];

        var filled = (PacketBase)Activator.CreateInstance(PacketRegistry.Create(id)!.GetType())!;
        if (TryWrite(PacketFiller.Fill(filled)) is { } payload && CanRead(id, payload))
            payloads.Add(payload);

        var random = new Random(id);
        for (int i = 0; i < RandomPayloads; i++)
        {
            payload = new byte[random.Next(140)];
            random.NextBytes(payload);
            if (CanRead(id, payload))
                payloads.Add(payload);
        }

        return payloads;
    }

    private static bool CanRead(byte id, byte[] payload)
        => PacketRegistry.TryRead(id, payload, out IPacket? packet) && TryWrite((PacketBase)packet!) is not null;

    // Filled and random values can contradict each other, for example a tile count and the tiles.
    private static byte[]? TryWrite(PacketBase packet)
    {
        try
        {
            return Wire.Write(packet);
        }
        catch (Exception exception) when (exception is InvalidOperationException or InvalidDataException or ArgumentException)
        {
            return null;
        }
    }
}
