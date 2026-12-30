namespace Spectre.Packets.World;

/// <summary>Placing or removing a chest or dresser.</summary>
[Packet((byte)PacketTypes.PlaceChest, PacketDirection.Both)]
public sealed class PlaceChestPacket : PacketBase
{
    public override byte Id => (byte)PacketTypes.PlaceChest;

    public ChestOperation Action { get; set; }
    public short TileX { get; set; }
    public short TileY { get; set; }
    public short Style { get; set; }

    /// <summary>Set by the server, -1 when placing failed. A client sends 0.</summary>
    public short ChestIndex { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte((byte)Action);
        writer.WriteInt16(TileX);
        writer.WriteInt16(TileY);
        writer.WriteInt16(Style);
        writer.WriteInt16(ChestIndex);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        Action = (ChestOperation)reader.ReadByte();
        TileX = reader.ReadInt16();
        TileY = reader.ReadInt16();
        Style = reader.ReadInt16();
        ChestIndex = reader.ReadInt16();
    }

    public override string ToString()
        => $"PlaceChest(Action={Action}, X={TileX}, Y={TileY}, Style={Style}, ChestIndex={ChestIndex})";
}
