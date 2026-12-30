namespace Spectre.Packets.Modules;

/// <summary>
/// Module ids inside packet 82. The game numbers modules in the order it registers them,
/// so clients until protocol 324 need <see cref="LegacyNetModuleIds"/>.
/// </summary>
public enum NetModuleIds : ushort
{
    Liquid = 0,
    Text = 1,
    Ping = 2,
    Ambience = 3,
    Bestiary = 4,
    CreativeUnlocks = 5,
    CreativePowers = 6,
    CreativeUnlocksPlayerReport = 7,
    TeleportPylon = 8,
    Particles = 9,
    CreativePowerPermissions = 10,
    Banners = 11,
    CraftingRequests = 12,
    LeashedEntity = 13,
    UnbreakableWallScan = 14,
}
