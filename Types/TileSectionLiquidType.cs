namespace Spectre.Packets.Types;

/// <summary>One more than the game's liquid ids, so that 0 can mean none.</summary>
public enum TileSectionLiquidType : byte
{
    None = 0,
    Water = 1,
    Lava = 2,
    Honey = 3,
    Shimmer = 4,
}
