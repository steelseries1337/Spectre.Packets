namespace Spectre.Packets.Connection;

/// <summary>Gives the client its player slot, the client then sends its character.</summary>
[Packet((byte)PacketTypes.ContinueConnecting, PacketDirection.ServerToClient)]
public sealed class ContinueConnecting : PacketBase
{
    public override byte Id => (byte)PacketTypes.ContinueConnecting;

    public byte PlayerSlot { get; set; }

    /// <summary>Stored as bit 2 of the server flags, which the client never reads. The game sends false.</summary>
    public bool ServerSpecialFlag { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        writer.WriteBoolean(ServerSpecialFlag);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        ServerSpecialFlag = reader.ReadBoolean();
    }
}
