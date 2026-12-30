namespace Spectre.Packets.Modules;

public struct NetLiquidChangeData
{
    /// <summary>X in the high 16 bits, Y in the low 16.</summary>
    public int PackedTileCoordinates { get; set; }
    public byte LiquidAmount { get; set; }

    /// <summary>0 water, 1 lava, 2 honey, 3 shimmer.</summary>
    public byte LiquidType { get; set; }

    public readonly void Serialize(BinaryWriter writer)
    {
        writer.Write(PackedTileCoordinates);
        writer.Write(LiquidAmount);
        writer.Write(LiquidType);
    }

    public readonly void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt32(PackedTileCoordinates);
        writer.WriteByte(LiquidAmount);
        writer.WriteByte(LiquidType);
    }

    public void Deserialize(BinaryReader reader)
    {
        PackedTileCoordinates = reader.ReadInt32();
        LiquidAmount = reader.ReadByte();
        LiquidType = reader.ReadByte();
    }

    public void Deserialize(ref PacketReader reader)
    {
        PackedTileCoordinates = reader.ReadInt32();
        LiquidAmount = reader.ReadByte();
        LiquidType = reader.ReadByte();
    }
}
