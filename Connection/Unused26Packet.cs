namespace Spectre.Packets.Connection;

/// <summary>Not used by the game.</summary>
[Packet((byte)PacketTypes.Unused26, PacketDirection.Both)]
public sealed class Unused26Packet : EmptyPacketBase
{
    public override byte Id => (byte)PacketTypes.Unused26;
}
