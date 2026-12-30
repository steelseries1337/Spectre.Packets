namespace Spectre.Packets.World;

/// <summary>Asks for one tile section.</summary>
[Packet((byte)PacketTypes.RequestSection, PacketDirection.ClientToServer)]
public sealed class RequestSection : PacketBase
{
    public override byte Id => (byte)PacketTypes.RequestSection;

    /// <summary>In sections, not tiles.</summary>
    public ushort SectionX { get; set; }
    public ushort SectionY { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteUInt16(SectionX);
        writer.WriteUInt16(SectionY);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        SectionX = reader.ReadUInt16();
        SectionY = reader.ReadUInt16();
    }
}
