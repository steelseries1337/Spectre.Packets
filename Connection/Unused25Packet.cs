namespace Spectre.Packets.Connection;

/// <summary>Not used by the game.</summary>
[Packet((byte)PacketTypes.Unused25, PacketDirection.Both)]
public sealed class Unused25Packet : EmptyPacketBase
{
    public override byte Id => (byte)PacketTypes.Unused25;
}
