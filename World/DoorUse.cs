namespace Spectre.Packets.World;

/// <summary>A door, trap door or tall gate opening or closing.</summary>
[Packet((byte)PacketTypes.DoorUse, PacketDirection.Both)]
public sealed class DoorUse : PacketBase
{
    public override byte Id => (byte)PacketTypes.DoorUse;

    /// <summary>0 and 1 open and close a door, 2 and 3 a trap door, 4 and 5 a tall gate.</summary>
    public byte Action { get; set; }

    public short TileX { get; set; }
    public short TileY { get; set; }

    /// <summary>1 opens a door to the right, 0 to the left. For a trap door, 1 means the player is above it.</summary>
    public byte DirectionFlag { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(Action);
        writer.WriteInt16(TileX);
        writer.WriteInt16(TileY);
        writer.WriteByte(DirectionFlag);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        Action = reader.ReadByte();
        TileX = reader.ReadInt16();
        TileY = reader.ReadInt16();
        DirectionFlag = reader.ReadByte();
    }
}
