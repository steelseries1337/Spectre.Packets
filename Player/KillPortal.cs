namespace Spectre.Packets.Player;

/// <summary>Asks the server to remove another player's portal.</summary>
[Packet((byte)PacketTypes.KillPortal, PacketDirection.ClientToServer)]
public sealed class KillPortal : PacketBase
{
    public override byte Id => (byte)PacketTypes.KillPortal;

    /// <summary>Player slot of the portal's owner.</summary>
    public ushort Owner { get; set; }

    /// <summary>Which of the two portals.</summary>
    public byte PortalId { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteUInt16(Owner);
        writer.WriteByte(PortalId);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        Owner = reader.ReadUInt16();
        PortalId = reader.ReadByte();
    }
}
