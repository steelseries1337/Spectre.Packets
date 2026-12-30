namespace Spectre.Packets.World;

[Packet((byte)PacketTypes.PaintTile, PacketDirection.Both)]
public sealed class PaintTile : PacketBase
{
    public override byte Id => (byte)PacketTypes.PaintTile;

    public short TileX { get; set; }
    public short TileY { get; set; }
    public byte PaintColor { get; set; }

    /// <summary>0 paints, anything else applies <see cref="PaintColor"/> as a coating.</summary>
    public byte PaintMode { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt16(TileX);
        writer.WriteInt16(TileY);
        writer.WriteByte(PaintColor);
        writer.WriteByte(PaintMode);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        TileX = reader.ReadInt16();
        TileY = reader.ReadInt16();
        PaintColor = reader.ReadByte();
        PaintMode = reader.ReadByte();
    }
}
