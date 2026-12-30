namespace Spectre.Packets.World;

[Packet((byte)PacketTypes.WeaponsRackTryPlacing, PacketDirection.ClientToServer)]
public sealed class WeaponsRackTryPlacing : ItemPlacementPacketBase
{
    public override byte Id => (byte)PacketTypes.WeaponsRackTryPlacing;
}
