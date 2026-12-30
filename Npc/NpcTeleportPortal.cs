namespace Spectre.Packets.Npc;

/// <summary>An NPC went through a portal.</summary>
[Packet((byte)PacketTypes.NpcTeleportPortal, PacketDirection.ServerToClient)]
public sealed class NpcTeleportPortal : PacketBase
{
    public override byte Id => (byte)PacketTypes.NpcTeleportPortal;

    public ushort NpcIndex { get; set; }
    public short PortalColorIndex { get; set; }
    public float PositionX { get; set; }
    public float PositionY { get; set; }
    public float VelocityX { get; set; }
    public float VelocityY { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteUInt16(NpcIndex);
        writer.WriteInt16(PortalColorIndex);
        writer.WriteSingle(PositionX);
        writer.WriteSingle(PositionY);
        writer.WriteSingle(VelocityX);
        writer.WriteSingle(VelocityY);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        NpcIndex = reader.ReadUInt16();
        PortalColorIndex = reader.ReadInt16();
        PositionX = reader.ReadSingle();
        PositionY = reader.ReadSingle();
        VelocityX = reader.ReadSingle();
        VelocityY = reader.ReadSingle();
    }
}
