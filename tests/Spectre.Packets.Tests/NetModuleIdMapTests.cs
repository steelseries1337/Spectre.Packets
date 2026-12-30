using Spectre.Packets.Modules;
using Xunit;

namespace Spectre.Packets.Tests;

public sealed class NetModuleIdMapTests
{
    [Theory]
    [InlineData(NetModuleIds.Liquid, 0)]
    [InlineData(NetModuleIds.Text, 1)]
    [InlineData(NetModuleIds.TeleportPylon, 7)]
    [InlineData(NetModuleIds.CraftingRequests, 11)]
    [InlineData(NetModuleIds.UnbreakableWallScan, 14)]
    public void Ids_MapBothWays(NetModuleIds modern, ushort legacy)
    {
        Assert.Equal(legacy, NetModuleIdMap.ToLegacy((ushort)modern));
        Assert.Equal((ushort)modern, NetModuleIdMap.ToModern(legacy));
    }

    [Fact]
    public void ModulesOfOneProtocol_HaveNoCounterpart()
    {
        Assert.Null(NetModuleIdMap.ToLegacy((ushort)NetModuleIds.CreativeUnlocks));
        Assert.Null(NetModuleIdMap.ToModern((ushort)LegacyNetModuleIds.TagEffectState));
    }

    [Fact]
    public void TagEffectState_IsWrittenUnderItsLegacyId()
    {
        var module = new NetTagEffectStateModulePayload
        {
            PlayerSlot = 16,
            MessageType = TagEffectStateMessageType.ApplyTagToNpc,
            NpcIndex = 22,
        };

        byte[] payload = Wire.Write(new LoadNetModulePacket { Module = module });

        Assert.Equal((ushort)LegacyNetModuleIds.TagEffectState, BitConverter.ToUInt16(payload, 0));
    }
}
