namespace Spectre.Packets.Connection;

/// <summary>Sent after the character, the server answers with the world info.</summary>
[Packet((byte)PacketTypes.ContinueConnecting2, PacketDirection.ClientToServer)]
public sealed class RequestWorldData : EmptyPacketBase
{
    public override byte Id => (byte)PacketTypes.ContinueConnecting2;
}
