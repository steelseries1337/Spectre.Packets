namespace Spectre.Packets.Player;

/// <summary>Mining damage of a tile. The server passes it on and others see the cracks.</summary>
[Packet((byte)PacketTypes.SyncTilePicking, PacketDirection.Both)]
public sealed class SyncTilePicking : PacketBase
{
    public override byte Id => (byte)PacketTypes.SyncTilePicking;

    public byte PlayerSlot { get; set; }
    public short TileX { get; set; }
    public short TileY { get; set; }

    /// <summary>Damage added to the tile, not the pickaxe power.</summary>
    public byte PickPower { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        writer.WriteInt16(TileX);
        writer.WriteInt16(TileY);
        writer.WriteByte(PickPower);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        TileX = reader.ReadInt16();
        TileY = reader.ReadInt16();
        PickPower = reader.ReadByte();
    }
}
