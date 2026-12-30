namespace Spectre.Packets.Player;

/// <summary>Ends the world download, the client spawns its player.</summary>
[Packet((byte)PacketTypes.PlayerSpawnSelf, PacketDirection.ServerToClient)]
public sealed class PlayerSpawnSelf : EmptyPacketBase
{
    public override byte Id => (byte)PacketTypes.PlayerSpawnSelf;
}
