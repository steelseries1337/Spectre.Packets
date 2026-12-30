namespace Spectre.Packets.Npc;

/// <summary>Makes the Dryad play her quest animation.</summary>
[Packet((byte)PacketTypes.RequestQuestEffect, PacketDirection.ClientToServer)]
public sealed class RequestQuestEffect : EmptyPacketBase
{
    public override byte Id => (byte)PacketTypes.RequestQuestEffect;
}
