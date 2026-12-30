namespace Spectre.Packets.World;

/// <summary>A switch or other wire trigger at a tile was used.</summary>
[Packet((byte)PacketTypes.HitSwitch, PacketDirection.Both)]
public sealed class HitSwitch : PacketBase
{
    public override byte Id => (byte)PacketTypes.HitSwitch;

    public short TileX { get; set; }
    public short TileY { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt16(TileX);
        writer.WriteInt16(TileY);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        TileX = reader.ReadInt16();
        TileY = reader.ReadInt16();
    }
}
