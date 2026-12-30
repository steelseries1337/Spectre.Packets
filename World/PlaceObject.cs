namespace Spectre.Packets.World;

/// <summary>Places an object larger than one tile.</summary>
[Packet((byte)PacketTypes.PlaceObject, PacketDirection.Both)]
public sealed class PlaceObject : PacketBase
{
    public override byte Id => (byte)PacketTypes.PlaceObject;

    public short TileX { get; set; }
    public short TileY { get; set; }
    public short ObjectType { get; set; }
    public short Style { get; set; }
    public byte Alternate { get; set; }
    public sbyte Random { get; set; }

    /// <summary>True for facing right.</summary>
    public bool Direction { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt16(TileX);
        writer.WriteInt16(TileY);
        writer.WriteInt16(ObjectType);
        writer.WriteInt16(Style);
        writer.WriteByte(Alternate);
        writer.WriteSByte(Random);
        writer.WriteBoolean(Direction);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        TileX = reader.ReadInt16();
        TileY = reader.ReadInt16();
        ObjectType = reader.ReadInt16();
        Style = reader.ReadInt16();
        Alternate = reader.ReadByte();
        Random = reader.ReadSByte();
        Direction = reader.ReadBoolean();
    }
}
