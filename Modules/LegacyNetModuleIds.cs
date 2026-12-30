namespace Spectre.Packets.Modules;

/// <summary>Module ids of protocols 315 to 324. <see cref="NetModuleIdMap"/> converts them.</summary>
public enum LegacyNetModuleIds : ushort
{
    Liquid = 0,
    Text = 1,
    Ping = 2,
    Ambience = 3,
    Bestiary = 4,
    CreativePowers = 5,
    CreativeUnlocksPlayerReport = 6,
    TeleportPylon = 7,
    Particles = 8,
    CreativePowerPermissions = 9,
    Banners = 10,
    CraftingRequests = 11,
    TagEffectState = 12,
    LeashedEntity = 13,
    UnbreakableWallScan = 14,
}
