namespace Spectre.Packets.World;

/// <summary>Plays a short tile animation.</summary>
[Packet((byte)PacketTypes.CreateTemporaryAnimation, PacketDirection.ServerToClient)]
public sealed class TemporaryAnimation : PacketBase
{
    public override byte Id => (byte)PacketTypes.CreateTemporaryAnimation;

    public short AnimationType { get; set; }
    public ushort TileType { get; set; }
    public short TileX { get; set; }
    public short TileY { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt16(AnimationType);
        writer.WriteUInt16(TileType);
        writer.WriteInt16(TileX);
        writer.WriteInt16(TileY);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        AnimationType = reader.ReadInt16();
        TileType = reader.ReadUInt16();
        TileX = reader.ReadInt16();
        TileY = reader.ReadInt16();
    }
}
