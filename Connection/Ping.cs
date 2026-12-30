namespace Spectre.Packets.Connection;

/// <summary>The server sends it back, the client that receives the answer measures the round trip.</summary>
[Packet((byte)PacketTypes.Ping, PacketDirection.Both)]
public sealed class Ping : EmptyPacketBase
{
    public override byte Id => (byte)PacketTypes.Ping;
}
