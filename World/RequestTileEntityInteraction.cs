namespace Spectre.Packets.World;

/// <summary>A player starts using a tile entity, or stops with id -1. The server confirms it to everyone.</summary>
[Packet((byte)PacketTypes.RequestTileEntityInteraction, PacketDirection.Both)]
public sealed class RequestTileEntityInteraction : PacketBase
{
    public override byte Id => (byte)PacketTypes.RequestTileEntityInteraction;

    public int TileEntityId { get; set; }
    public byte PlayerSlot { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt32(TileEntityId);
        writer.WriteByte(PlayerSlot);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        TileEntityId = reader.ReadInt32();
        PlayerSlot = reader.ReadByte();
    }
}
