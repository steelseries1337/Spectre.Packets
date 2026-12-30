namespace Spectre.Packets.World;

/// <summary>An item only the receiving player sees and can pick up.</summary>
[Packet((byte)PacketTypes.UpdateItemDrop, PacketDirection.ServerToClient)]
public sealed class UpdateItemDrop : WorldItemSyncPacketBase
{
    public override byte Id => (byte)PacketTypes.UpdateItemDrop;
}
