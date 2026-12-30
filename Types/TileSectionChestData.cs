namespace Spectre.Packets.Types;

public sealed class TileSectionChestData
{
    public short ChestId { get; set; }
    public short TileX { get; set; }
    public short TileY { get; set; }
    public string Name { get; set; } = string.Empty;
}
