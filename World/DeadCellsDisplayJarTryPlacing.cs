namespace Spectre.Packets.World;

[Packet((byte)PacketTypes.DeadCellsDisplayJarTryPlacing, PacketDirection.ClientToServer)]
public sealed class DeadCellsDisplayJarTryPlacing : ItemPlacementPacketBase
{
    public override byte Id => (byte)PacketTypes.DeadCellsDisplayJarTryPlacing;
}
