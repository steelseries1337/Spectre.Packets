namespace Spectre.Packets.Npc;

/// <summary>Asks to spawn an NPC the player fished up.</summary>
[Packet((byte)PacketTypes.FishOutNPC, PacketDirection.ClientToServer)]
public sealed class FishOutNpc : PacketBase
{
    public override byte Id => (byte)PacketTypes.FishOutNPC;

    /// <summary>In tiles.</summary>
    public ushort TileX { get; set; }
    public ushort TileY { get; set; }
    public short NpcNetId { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteUInt16(TileX);
        writer.WriteUInt16(TileY);
        writer.WriteInt16(NpcNetId);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        TileX = reader.ReadUInt16();
        TileY = reader.ReadUInt16();
        NpcNetId = reader.ReadInt16();
    }
}
