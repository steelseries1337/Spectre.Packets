namespace Spectre.Packets.World;

/// <summary>The plain kinds are for tile 21, the dresser ones for tile 88 and the second chests for tile 467.</summary>
public enum ChestOperation : byte
{
    PlaceChest = 0,
    DestroyChest = 1,
    PlaceDresser = 2,
    DestroyDresser = 3,
    PlaceChest2 = 4,
    DestroyChest2 = 5
}
