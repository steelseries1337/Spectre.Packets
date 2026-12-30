namespace Spectre.Packets.Types;

public abstract class LeashedAnchorTileEntityData : TileEntityNetworkData
{
    public short ItemType { get; set; }

    protected override void SerializeExtra(ref PacketWriter writer) => writer.WriteInt16(ItemType);

    protected override void DeserializeExtra(ref PacketReader reader) => ItemType = reader.ReadInt16();

    public override void Reset()
    {
        base.Reset();
        ItemType = 0;
    }
}
