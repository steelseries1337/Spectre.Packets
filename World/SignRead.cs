namespace Spectre.Packets.World;

/// <summary>A player wants to read the sign at this tile.</summary>
[Packet((byte)PacketTypes.SignRead, PacketDirection.ClientToServer)]
public sealed class SignRead : PacketBase
{
    public override byte Id => (byte)PacketTypes.SignRead;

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
