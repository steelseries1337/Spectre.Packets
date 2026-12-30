namespace Spectre.Packets.World;

/// <summary>Starts or ends a party.</summary>
[Packet((byte)PacketTypes.ToggleParty, PacketDirection.ClientToServer)]
public sealed class ToggleParty : EmptyPacketBase
{
    public override byte Id => (byte)PacketTypes.ToggleParty;
}
