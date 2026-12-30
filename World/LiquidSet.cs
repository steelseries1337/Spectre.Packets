namespace Spectre.Packets.World;

/// <summary>Liquid on one tile, a client sends it after using a bucket or a sponge.</summary>
[Packet((byte)PacketTypes.LiquidSet, PacketDirection.Both)]
public sealed class LiquidSet : PacketBase
{
    public override byte Id => (byte)PacketTypes.LiquidSet;

    public short TileX { get; set; }
    public short TileY { get; set; }
    public byte LiquidAmount { get; set; }
    public byte LiquidType { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt16(TileX);
        writer.WriteInt16(TileY);
        writer.WriteByte(LiquidAmount);
        writer.WriteByte(LiquidType);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        TileX = reader.ReadInt16();
        TileY = reader.ReadInt16();
        LiquidAmount = reader.ReadByte();
        LiquidType = reader.ReadByte();
    }
}
