namespace Spectre.Packets.World;

/// <summary>An item enemies cannot pick up yet. Until protocol 324, then <see cref="ItemDrop"/> carries it.</summary>
[Packet((byte)PacketTypes.SyncItemCannotBeTakenByEnemies, PacketDirection.Both)]
public sealed class SyncItemCannotBeTakenByEnemies : WorldItemSyncPacketBase
{
    public override byte Id => (byte)PacketTypes.SyncItemCannotBeTakenByEnemies;

    protected override bool SupportsEnemyTakeDelay => true;
}
