namespace Spectre.Packets.Player;

/// <summary>Not used by the game.</summary>
[Packet((byte)PacketTypes.Unknown44, PacketDirection.Both)]
public sealed class Unknown44Packet : EmptyPacketBase
{
    public override byte Id => (byte)PacketTypes.Unknown44;
}
