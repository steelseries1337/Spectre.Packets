namespace Spectre.Packets.World;

/// <summary>Asks to start the next wave of the Old One's Army now.</summary>
[Packet((byte)PacketTypes.CrystalInvasionRequestedToSkipWaitTime, PacketDirection.ClientToServer)]
public sealed class CrystalInvasionRequestedToSkipWaitTime : EmptyPacketBase
{
    public override byte Id => (byte)PacketTypes.CrystalInvasionRequestedToSkipWaitTime;
}
