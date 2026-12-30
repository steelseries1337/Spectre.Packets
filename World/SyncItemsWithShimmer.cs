namespace Spectre.Packets.World;

/// <summary>An item with its shimmer state. Until protocol 324, then <see cref="ItemDrop"/> carries it.</summary>
[Packet((byte)PacketTypes.SyncItemsWithShimmer, PacketDirection.Both)]
public sealed class SyncItemsWithShimmer : WorldItemSyncPacketBase
{
    public override byte Id => (byte)PacketTypes.SyncItemsWithShimmer;

    protected override bool SupportsShimmerData => true;
}
