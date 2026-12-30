namespace Spectre.Packets.Connection;

/// <summary>Not used by the game.</summary>
[Packet((byte)PacketTypes.SocialHandshake, PacketDirection.Both)]
public sealed class SocialHandshake : EmptyPacketBase
{
    public override byte Id => (byte)PacketTypes.SocialHandshake;
}
