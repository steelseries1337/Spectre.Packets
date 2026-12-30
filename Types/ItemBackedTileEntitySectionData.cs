namespace Spectre.Packets.Types;

public abstract class ItemBackedTileEntitySectionData : TileEntitySectionData
{
    public TileEntityItemData Item { get; } = new();

    protected override void SerializeExtra(ref PacketWriter writer) => Item.Serialize(ref writer);

    protected override void DeserializeExtra(ref PacketReader reader) => Item.Deserialize(ref reader);
}
