namespace Spectre.Packets.Types;

public abstract class ItemBackedTileEntityData : TileEntityNetworkData
{
    public TileEntityItemData Item { get; } = new();

    protected override void SerializeExtra(ref PacketWriter writer) => Item.Serialize(ref writer);

    protected override void DeserializeExtra(ref PacketReader reader) => Item.Deserialize(ref reader);

    public override void Reset()
    {
        base.Reset();
        Item.Reset();
    }
}
