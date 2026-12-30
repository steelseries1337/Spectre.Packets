using System.Reflection;
using Spectre.Packets.Connection;
using Spectre.Packets.Npc;
using Spectre.Packets.Player;
using Spectre.Packets.Proxy;
using Spectre.Packets.World;
using Xunit;

namespace Spectre.Packets.Tests;

public sealed class PacketRegistryTests
{
    private const byte CustomId = 251;
    private const byte PlaceholderId = (byte)PacketTypes.Placeholder;
    private const byte ProxyControlId = (byte)PacketTypes.ProxyControl;

    private static readonly Assembly Library = typeof(IPacket).Assembly;

    [Fact]
    public void EveryIdOfTheGame_IsRegistered()
    {
        byte[] missing = Enumerable.Range(1, 165)
            .Select(id => (byte)id)
            .Where(id => !PacketRegistry.IsRegistered(id))
            .ToArray();

        Assert.Empty(missing);
        Assert.True(PacketRegistry.IsRegistered(ProxyControlId));
        Assert.False(PacketRegistry.IsRegistered(0));
    }

    [Fact]
    public void EveryPacket_HasAnAttributeWithItsOwnId()
    {
        IEnumerable<Type> types = Library.GetTypes()
            .Where(type => type is { IsAbstract: false, IsClass: true } && type.IsAssignableTo(typeof(IPacket)));

        foreach (Type type in types)
        {
            var attribute = type.GetCustomAttribute<PacketAttribute>();
            var packet = (IPacket)Activator.CreateInstance(type)!;

            Assert.True(attribute is not null, $"{type.Name} has no attribute.");
            Assert.Equal(attribute.Id, packet.Id);
            Assert.True(PacketRegistry.TryGetDirection(packet.Id, out PacketDirection direction));
            Assert.Equal(attribute.Direction, direction);
        }
    }

    [Theory]
    [InlineData(13, typeof(PlayerUpdate))]
    [InlineData(162, typeof(DamageNpcAck))]
    [InlineData(163, typeof(ServerInfo))]
    [InlineData(164, typeof(PlayerPlatformInfo))]
    [InlineData(165, typeof(CustomServerAck))]
    public void Create_ReturnsTheTypeOfTheId(byte id, Type type)
        => Assert.IsType(type, PacketRegistry.Create(id));

    [Fact]
    public void UnknownId_IsReportedByEveryMethod()
    {
        Assert.Null(PacketRegistry.Create(0));
        Assert.Null(PacketRegistry.Read(0, new BinaryReader(Stream.Null)));
        Assert.False(PacketRegistry.TryRead(0, [], out IPacket? packet));
        Assert.Null(packet);
        Assert.False(PacketRegistry.TryGetDirection(0, out _));
        Assert.Throws<InvalidDataException>(() => PacketRegistry.ParseStrict(0, []));
    }

    [Fact]
    public void LeftoverBytes_OnlyFailTheStrictParse()
    {
        byte[] payload = [.. Wire.Write(SamplePackets.PlayerUpdate()), 0xFE];

        Assert.True(PacketRegistry.TryRead((byte)PacketTypes.PlayerUpdate, payload, out _));
        Assert.Throws<InvalidDataException>(() => PacketRegistry.ParseStrict((byte)PacketTypes.PlayerUpdate, payload));
    }

    [Fact]
    public void TruncatedPayload_FailsBothParses()
    {
        byte[] payload = Wire.Write(SamplePackets.PlayerUpdate())[..^1];

        Assert.False(PacketRegistry.TryRead((byte)PacketTypes.PlayerUpdate, payload, out IPacket? packet));
        Assert.Null(packet);
        Assert.ThrowsAny<Exception>(() => PacketRegistry.ParseStrict((byte)PacketTypes.PlayerUpdate, payload));
    }

    [Fact]
    public void Initialize_RegistersPacketsOfAnotherAssembly()
    {
        PacketRegistry.Initialize(typeof(CustomPacket).Assembly);
        try
        {
            byte[] frame = PacketRegistry.Write(new CustomPacket { Value = 0x01020304 });

            Assert.Equal([7, 0, CustomId, 4, 3, 2, 1], frame);
            var parsed = Assert.IsType<CustomPacket>(PacketRegistry.ParseStrict(CustomId, frame.AsSpan(RawPacket.HeaderSize)));
            Assert.Equal(0x01020304, parsed.Value);
            Assert.True(PacketRegistry.IsRegistered((byte)PacketTypes.PlayerUpdate));
        }
        finally
        {
            PacketRegistry.InitializeFiltered(_ => false, typeof(CustomPacket).Assembly);
        }

        Assert.False(PacketRegistry.IsRegistered(CustomId));
    }

    [Fact]
    public void ExcludeProxyPackets_RemovesOnlyTheProxyIds()
    {
        byte[] before = [.. PacketRegistry.RegisteredIds];
        Assert.Contains(PlaceholderId, before);
        Assert.Contains(ProxyControlId, before);

        try
        {
            // The library has been scanned already, the filter has to work all the same.
            PacketRegistry.InitializeFiltered(PacketRegistry.ExcludeProxyPackets);

            Assert.Equal(before.Except([PlaceholderId, ProxyControlId]), PacketRegistry.RegisteredIds);
            Assert.Null(PacketRegistry.Create(PlaceholderId));
            Assert.Null(PacketRegistry.Create(ProxyControlId));
        }
        finally
        {
            PacketRegistry.InitializeFiltered(_ => true);
        }

        Assert.Equal(before, PacketRegistry.RegisteredIds);
    }

    [Fact]
    public void ExcludeProxyPackets_KeepsThePacketsOfTheGame()
    {
        Assert.False(PacketRegistry.ExcludeProxyPackets(typeof(ProxyControlPacket)));
        Assert.False(PacketRegistry.ExcludeProxyPackets(typeof(ProxyPlaceholderPacket)));
        Assert.True(PacketRegistry.ExcludeProxyPackets(typeof(WorldInfo)));
    }

    /// <summary>Implements the interface directly, so it is read and written through the stream overloads.</summary>
    private sealed class CustomPacket : IPacket
    {
        public byte Id => CustomId;

        public int Value { get; set; }

        public void Serialize(BinaryWriter bw) => bw.Write(Value);

        public void Deserialize(BinaryReader br) => Value = br.ReadInt32();
    }
}
