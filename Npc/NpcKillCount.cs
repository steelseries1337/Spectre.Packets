namespace Spectre.Packets.Npc;

/// <summary>Not used by the game.</summary>
[Packet((byte)PacketTypes.NpcKillCount, PacketDirection.Both)]
public sealed class NpcKillCount : EmptyPacketBase
{
    public override byte Id => (byte)PacketTypes.NpcKillCount;
}
