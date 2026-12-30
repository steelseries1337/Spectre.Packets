namespace Spectre.Packets.World;

/// <summary>An item in the world. A client sends item index 400 to create a new one.</summary>
[Packet((byte)PacketTypes.ItemDrop, PacketDirection.Both)]
public sealed class ItemDrop : WorldItemSyncPacketBase
{
    public override byte Id => (byte)PacketTypes.ItemDrop;
}
