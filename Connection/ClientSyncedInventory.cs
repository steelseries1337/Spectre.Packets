namespace Spectre.Packets.Connection;

/// <summary>Sent by the client after it has synced changes to its inventory. The game's server ignores it.</summary>
[Packet((byte)PacketTypes.ClientSyncedInventory, PacketDirection.ClientToServer)]
public sealed class ClientSyncedInventory : EmptyPacketBase
{
    public override byte Id => (byte)PacketTypes.ClientSyncedInventory;
}
