namespace Spectre.Packets.World;

/// <summary>Unlocks or locks what stands at a tile.</summary>
[Packet((byte)PacketTypes.ChestUnlock, PacketDirection.Both)]
public sealed class ChestUnlock : PacketBase
{
    public override byte Id => (byte)PacketTypes.ChestUnlock;

    /// <summary>1 unlocks a chest, 2 unlocks a door, 3 locks a chest.</summary>
    public byte Action { get; set; }

    public short TileX { get; set; }
    public short TileY { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(Action);
        writer.WriteInt16(TileX);
        writer.WriteInt16(TileY);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        Action = reader.ReadByte();
        TileX = reader.ReadInt16();
        TileY = reader.ReadInt16();
    }
}
