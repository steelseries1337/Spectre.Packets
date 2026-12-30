namespace Spectre.Packets.Npc;

/// <summary>Shield left on the four celestial pillars.</summary>
[Packet((byte)PacketTypes.UpdateShieldStrengths, PacketDirection.ServerToClient)]
public sealed class UpdateShieldStrengths : PacketBase
{
    public override byte Id => (byte)PacketTypes.UpdateShieldStrengths;

    public ushort Solar { get; set; }
    public ushort Vortex { get; set; }
    public ushort Nebula { get; set; }
    public ushort Stardust { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteUInt16(Solar);
        writer.WriteUInt16(Vortex);
        writer.WriteUInt16(Nebula);
        writer.WriteUInt16(Stardust);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        Solar = reader.ReadUInt16();
        Vortex = reader.ReadUInt16();
        Nebula = reader.ReadUInt16();
        Stardust = reader.ReadUInt16();
    }
}
