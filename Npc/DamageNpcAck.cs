namespace Spectre.Packets.Npc;

/// <summary>Tells a client its NPC hit was handled, so it drops the predicted damage. Since protocol 325.</summary>
[Packet((byte)PacketTypes.DamageNpcAck, PacketDirection.ServerToClient)]
public sealed class DamageNpcAck : EmptyPacketBase
{
    public override byte Id => (byte)PacketTypes.DamageNpcAck;

    public override string ToString() => "DamageNpcAck()";
}
