using Spectre.Packets.Modules;
using Xunit;

namespace Spectre.Packets.Tests;

public sealed class NetModuleTests
{
    [Fact]
    public void CreativePowers_KeepOneFlagPerPlayer()
    {
        var sample = SamplePackets.Modules().OfType<NetCreativePowersModulePayload>().Single();

        LoadNetModulePacket parsed = Wire.RoundTrip(new LoadNetModulePacket { Module = sample });

        var module = Assert.IsType<NetCreativePowersModulePayload>(parsed.Module);
        Assert.Equal((ushort)CreativePowerId.Godmode, module.PowerId);
        Assert.Equal(CreativePowerPayloadKind.PerPlayerToggle, module.PayloadKind);
        Assert.Equal(PerPlayerTogglePowerMessageType.SyncEveryone, module.PerPlayerToggleMessageType);
        Assert.Equal(sample.PlayerStates, module.PlayerStates);
    }

    [Fact]
    public void LeashedEntity_FullSyncKeepsItsFields()
    {
        var sample = SamplePackets.Modules().OfType<NetLeashedEntityModulePayload>().Single();

        LoadNetModulePacket parsed = Wire.RoundTrip(new LoadNetModulePacket { Module = sample });

        Assert.Equivalent(sample, Assert.IsType<NetLeashedEntityModulePayload>(parsed.Module), strict: true);
    }

    [Fact]
    public void LeashedEntity_KeepsEveryStepOfAKitesRotation()
    {
        var kite = new NetLeashedEntityModulePayload
        {
            MessageType = LeashedEntityMessageType.PartialSync,
            EntityType = (int)LeashedEntityNetworkType.Kite
        };
        byte[] payload = Wire.Write(new LoadNetModulePacket { Module = kite });
        int rotation = payload.Length - 3 * sizeof(float) - 1;

        for (int step = 0; step <= byte.MaxValue; step++)
        {
            payload[rotation] = (byte)step;
            Assert.Equal(payload, Wire.Write(Wire.Read<LoadNetModulePacket>(payload)));
        }
    }

    [Fact]
    public void CreativeUnlocks_AreAnItemAndATotal()
    {
        byte[] payload = [(byte)NetModuleIds.CreativeUnlocks, 0, 0xA0, 0x0F, 0x2C, 0x01];

        var packet = Wire.Read<LoadNetModulePacket>(payload);

        var module = Assert.IsType<NetCreativeUnlocksModulePayload>(packet.Module);
        Assert.Equal(4000, module.ItemId);
        Assert.Equal(300, module.SacrificeCount);
        Assert.Equal(payload, Wire.Write(packet));
    }

    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(7)]
    [InlineData(35)]
    public void CreativePowersOfAnOlderClientStayRaw(int length)
    {
        byte[] payload = [(byte)LegacyNetModuleIds.CreativePowers, 0, .. new byte[length]];

        var packet = Wire.Read<LoadNetModulePacket>(payload);

        Assert.Null(packet.Module);
        Assert.Equal(length, packet.RawPayload.Length);
        Assert.Equal(payload, Wire.Write(packet));
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    public void Crafting_OneByteIsAnAnswer(byte answer, bool approved)
    {
        var module = ReadCrafting(answer);

        Assert.Equal(CraftingRequestsMessageKind.Response, module.Kind);
        Assert.Equal(approved, module.Approved);
    }

    [Fact]
    public void Crafting_TwoCountsAreARequest()
    {
        Assert.Equal(CraftingRequestsMessageKind.Request, ReadCrafting(0, 0).Kind);

        NetCraftingRequestsModulePayload module = ReadCrafting(1, 0xF4, 0x01, 0, 0, 12, 2, 7, 18);

        CraftingRequestItemData item = Assert.Single(module.RequestedItems);
        Assert.Equal((500, 12), (item.ItemIdOrRecipeGroup, item.Stack));
        Assert.Equal([7, 18], module.ChestIndices);
    }

    [Theory]
    [InlineData(new byte[] { 0, 0, 1 })]
    [InlineData(new byte[] { 0xFF, 0xFF, 0xFF, 0xFF, 0x0F, 0 })]
    public void Crafting_RejectsLeftoverBytesAndNegativeCounts(byte[] payload)
        => Assert.Throws<InvalidDataException>(() => ReadCrafting(payload));

    private static NetCraftingRequestsModulePayload ReadCrafting(params byte[] payload)
    {
        var packet = Wire.Read<LoadNetModulePacket>([(byte)NetModuleIds.CraftingRequests, 0, .. payload]);
        return Assert.IsType<NetCraftingRequestsModulePayload>(packet.Module);
    }
}
