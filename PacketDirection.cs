namespace Spectre.Packets;

[Flags]
public enum PacketDirection
{
    ServerToClient = 1,
    ClientToServer = 2,
    Both = ServerToClient | ClientToServer,
}
