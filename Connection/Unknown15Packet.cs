namespace Spectre.Packets.Connection;

/// <summary>Not used by the game.</summary>
[Packet((byte)PacketTypes.Unknown15, PacketDirection.Both)]
public sealed class Unknown15Packet : EmptyPacketBase
{
    public override byte Id => (byte)PacketTypes.Unknown15;
}
