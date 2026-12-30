namespace Spectre.Packets.Player;

/// <summary>The sender handed in today's angler quest.</summary>
[Packet((byte)PacketTypes.CompleteAnglerQuest, PacketDirection.ClientToServer)]
public sealed class CompleteAnglerQuest : EmptyPacketBase
{
    public override byte Id => (byte)PacketTypes.CompleteAnglerQuest;
}
