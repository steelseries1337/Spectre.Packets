using Spectre.Packets.Npc;
using Spectre.Packets.Player;
using Xunit;

namespace Spectre.Packets.Tests;

public sealed class PacketPoolingTests
{
    public static TheoryData<byte> PooledIds => [.. PacketRegistry.RegisteredIds.Where(PacketRegistry.IsPooled)];

    [Fact]
    public void FrequentPackets_ArePooled()
    {
        Assert.True(PacketRegistry.IsPooled((byte)PacketTypes.PlayerUpdate));
        Assert.True(PacketRegistry.IsPooled((byte)PacketTypes.NpcUpdate));
        Assert.True(PacketRegistry.IsPooled((byte)PacketTypes.ProjectileNew));
        Assert.True(PacketRegistry.IsPooled((byte)PacketTypes.LoadNetModule));
    }

    [Theory]
    [MemberData(nameof(PooledIds))]
    public void Reset_BringsBackEveryDefault(byte id)
    {
        Type type = PacketRegistry.Create(id)!.GetType();
        var packet = (IPacket)Activator.CreateInstance(type)!;

        PacketFiller.Fill(packet).Reset();

        Assert.Equivalent(Activator.CreateInstance(type), packet, strict: true);
    }

    [Theory]
    [MemberData(nameof(PooledIds))]
    public void ReusedPacket_KeepsNothingOfThePreviousOne(byte id)
    {
        List<byte[]> payloads = PayloadSamples.For(id);
        Type type = PacketRegistry.Create(id)!.GetType();

        foreach ((byte[] previous, byte[] next) in payloads.Zip([.. payloads.Skip(1), payloads[0]]))
        {
            var reader = new PacketReader(next);
            var fresh = (PacketBase)Activator.CreateInstance(type)!;
            fresh.Deserialize(ref reader);

            Assert.True(PacketRegistry.TryRead(id, previous, out IPacket? first));
            PacketRegistry.Return(first);
            Assert.True(PacketRegistry.TryRead(id, next, out IPacket? reused));

            Assert.Same(first, reused);
            Assert.Equal(Wire.Write(fresh), Wire.Write((PacketBase)reused!));
            PacketRegistry.Return(reused);
        }
    }

    [Fact]
    public void PacketWithoutReset_IsNeverReused()
    {
        byte id = (byte)PacketTypes.Disconnect;
        Assert.False(PacketRegistry.IsPooled(id));

        IPacket first = PacketRegistry.Create(id)!;
        PacketRegistry.Return(first);

        Assert.NotSame(first, PacketRegistry.Create(id));
    }

    [Fact]
    public void ForeignTypeWithTheIdOfAPooledPacket_DoesNotEnterThePool()
    {
        var foreign = new ForeignPlayerUpdate(value: 1);

        PacketRegistry.Return(foreign);

        Assert.IsType<PlayerUpdate>(PacketRegistry.Create(foreign.Id));
    }

    [Fact]
    public void NpcUpdate_KeepsItsArrays()
    {
        NpcUpdate packet = SamplePackets.NpcUpdate();
        (bool[] hasAi, float[] ai) = (packet.HasAi, packet.Ai);

        packet.Reset();
        var reader = new PacketReader(Wire.Write(SamplePackets.NpcUpdate()));
        packet.Deserialize(ref reader);

        Assert.Same(hasAi, packet.HasAi);
        Assert.Same(ai, packet.Ai);
    }

    // The registry skips types without a parameterless constructor, so this one never registers itself.
    private sealed class ForeignPlayerUpdate(byte value) : PacketBase
    {
        public override byte Id => (byte)PacketTypes.PlayerUpdate;

        public override void Serialize(ref PacketWriter writer) => writer.WriteByte(value);

        public override void Deserialize(ref PacketReader reader) => reader.ReadByte();
    }
}
