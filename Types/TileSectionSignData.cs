namespace Spectre.Packets.Types;

public sealed class TileSectionSignData
{
    public short SignId { get; set; }
    public short TileX { get; set; }
    public short TileY { get; set; }
    public string Text { get; set; } = string.Empty;
}
