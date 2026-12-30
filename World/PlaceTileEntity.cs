using Spectre.Packets.Types;

namespace Spectre.Packets.World;

/// <summary>Asks to create a tile entity at a tile.</summary>
[Packet((byte)PacketTypes.PlaceTileEntity, PacketDirection.ClientToServer)]
public sealed class PlaceTileEntity : PacketBase
{
    public override byte Id => (byte)PacketTypes.PlaceTileEntity;

    public short TileX { get; set; }
    public short TileY { get; set; }

    /// <summary>A <see cref="TileEntityNetworkType"/> value.</summary>
    public byte TileEntityType { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt16(TileX);
        writer.WriteInt16(TileY);
        writer.WriteByte(TileEntityType);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        TileX = reader.ReadInt16();
        TileY = reader.ReadInt16();
        TileEntityType = reader.ReadByte();
    }
}
