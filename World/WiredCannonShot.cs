namespace Spectre.Packets.World;

/// <summary>A wired cannon fired. Only the player in <see cref="PlayerSlot"/> acts on it.</summary>
[Packet((byte)PacketTypes.WiredCannonShot, PacketDirection.ServerToClient)]
public sealed class WiredCannonShot : PacketBase
{
    public override byte Id => (byte)PacketTypes.WiredCannonShot;

    public short Damage { get; set; }
    public float KnockBack { get; set; }
    public short TileX { get; set; }
    public short TileY { get; set; }
    public short Angle { get; set; }

    /// <summary>The kind of cannon shot, not an item type.</summary>
    public short AmmoType { get; set; }
    public byte PlayerSlot { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt16(Damage);
        writer.WriteSingle(KnockBack);
        writer.WriteInt16(TileX);
        writer.WriteInt16(TileY);
        writer.WriteInt16(Angle);
        writer.WriteInt16(AmmoType);
        writer.WriteByte(PlayerSlot);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        Damage = reader.ReadInt16();
        KnockBack = reader.ReadSingle();
        TileX = reader.ReadInt16();
        TileY = reader.ReadInt16();
        Angle = reader.ReadInt16();
        AmmoType = reader.ReadInt16();
        PlayerSlot = reader.ReadByte();
    }
}
