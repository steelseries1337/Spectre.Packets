namespace Spectre.Packets.Types;

/// <summary>What of a mannequin changes.</summary>
public enum DisplayDollItemSyncCommand : byte
{
    Equipment = 0,
    Dye = 1,
    Pose = 2,
    Misc = 3,
}
