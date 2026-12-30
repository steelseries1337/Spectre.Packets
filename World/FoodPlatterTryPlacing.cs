namespace Spectre.Packets.World;

[Packet((byte)PacketTypes.FoodPlatterTryPlacing, PacketDirection.ClientToServer)]
public sealed class FoodPlatterTryPlacing : ItemPlacementPacketBase
{
    public override byte Id => (byte)PacketTypes.FoodPlatterTryPlacing;
}
