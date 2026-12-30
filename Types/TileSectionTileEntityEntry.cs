namespace Spectre.Packets.Types;

public sealed class TileSectionTileEntityEntry
{
    public int EntityId { get; set; }
    public TileEntitySectionData Data { get; set; } = new TrainingDummyTileEntitySectionData();
}
