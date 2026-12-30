namespace Spectre.Packets.Types;

/// <summary>Updates carry no sensor state, sections do: <see cref="LogicSensorTileEntitySectionData"/>.</summary>
public sealed class LogicSensorTileEntityData : TileEntityNetworkData
{
    public override TileEntityNetworkType Type => TileEntityNetworkType.LogicSensor;
}
