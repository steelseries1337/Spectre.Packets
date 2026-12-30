namespace Spectre.Packets.World;

/// <summary>Removes an item from the world.</summary>
[Packet((byte)PacketTypes.SyncItemDespawn, PacketDirection.Both)]
public sealed class ItemRemove : PacketBase
{
    public override byte Id => (byte)PacketTypes.SyncItemDespawn;

    public short ItemIndex { get; set; }

    public override void Serialize(ref PacketWriter writer) => writer.WriteInt16(ItemIndex);
    public override void Deserialize(ref PacketReader reader) => ItemIndex = reader.ReadInt16();
}
