namespace Spectre.Packets.Connection;

/// <summary>Ends the join. A client on a team answers with its team.</summary>
[Packet((byte)PacketTypes.FinishedConnectingToServer, PacketDirection.ServerToClient)]
public sealed class FinishedConnectingToServer : EmptyPacketBase
{
    public override byte Id => (byte)PacketTypes.FinishedConnectingToServer;
}
