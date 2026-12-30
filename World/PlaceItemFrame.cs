namespace Spectre.Packets.World;

[Packet((byte)PacketTypes.PlaceItemFrame, PacketDirection.ClientToServer)]
public sealed class PlaceItemFrame : ItemPlacementPacketBase
{
    public override byte Id => (byte)PacketTypes.PlaceItemFrame;
}
