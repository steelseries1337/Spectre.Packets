namespace Spectre.Packets.Npc;

/// <summary>Where a town NPC lives.</summary>
[Packet((byte)PacketTypes.UpdateNPCHome, PacketDirection.Both)]
public sealed class UpdateNpcHome : PacketBase
{
    public override byte Id => (byte)PacketTypes.UpdateNPCHome;

    public short NpcIndex { get; set; }
    public short HomeTileX { get; set; }
    public short HomeTileY { get; set; }

    /// <summary>
    /// From the server: 1 homeless, 2 assigns the room. From a client: 1 evicts, anything else moves the NPC.
    /// </summary>
    public byte Mode { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt16(NpcIndex);
        writer.WriteInt16(HomeTileX);
        writer.WriteInt16(HomeTileY);
        writer.WriteByte(Mode);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        NpcIndex = reader.ReadInt16();
        HomeTileX = reader.ReadInt16();
        HomeTileY = reader.ReadInt16();
        Mode = reader.ReadByte();
    }
}
