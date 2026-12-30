namespace Spectre.Packets.Modules;

public static class NetModuleIdMap
{
    /// <summary>Returns null for a module that protocols before 325 do not have: the packet must be dropped.</summary>
    public static ushort? ToLegacy(ushort modernId) => (NetModuleIds)modernId switch
    {
        NetModuleIds.CreativeUnlocks => null,
        > NetModuleIds.CreativeUnlocks and <= NetModuleIds.CraftingRequests => (ushort)(modernId - 1),
        _ => modernId
    };

    /// <summary>Returns null for a module that protocol 325 removed: the packet must be dropped.</summary>
    public static ushort? ToModern(ushort legacyId) => (LegacyNetModuleIds)legacyId switch
    {
        LegacyNetModuleIds.TagEffectState => null,
        >= LegacyNetModuleIds.CreativePowers and < LegacyNetModuleIds.TagEffectState => (ushort)(legacyId + 1),
        _ => legacyId
    };
}
