namespace Spectre.Packets.Npc;

/// <summary>A player lets a caught critter go.</summary>
[Packet((byte)PacketTypes.ReleaseNPC, PacketDirection.ClientToServer)]
public sealed class ReleaseNpc : PacketBase
{
    public override byte Id => (byte)PacketTypes.ReleaseNPC;

    /// <summary>In pixels despite the name, like <see cref="TileY"/>.</summary>
    public int TileX { get; set; }
    public int TileY { get; set; }
    public short NpcNetId { get; set; }
    public byte Style { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt32(TileX);
        writer.WriteInt32(TileY);
        writer.WriteInt16(NpcNetId);
        writer.WriteByte(Style);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        TileX = reader.ReadInt32();
        TileY = reader.ReadInt32();
        NpcNetId = reader.ReadInt16();
        Style = reader.ReadByte();
    }
}
