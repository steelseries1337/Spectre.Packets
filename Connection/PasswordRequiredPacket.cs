namespace Spectre.Packets.Packets;

[Packet((byte)PacketTypes.PasswordRequired, PacketDirection.ServerToClient)]
public sealed class PasswordRequiredPacket : EmptyPacketBase
{
    public override byte Id => (byte)PacketTypes.PasswordRequired;

    public override string ToString() => "PasswordRequired()";
}
