namespace Spectre.Packets.Modules;

/// <summary>What follows the power id.</summary>
public enum CreativePowerPayloadKind : byte
{
    SharedButton = 0,
    SharedToggle = 1,
    SharedSlider = 2,
    PerPlayerToggle = 3,
    PerPlayerSlider = 4
}
