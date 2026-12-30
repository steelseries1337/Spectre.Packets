namespace Spectre.Packets.Player;

/// <summary>Rotation and swing of the held item. The server passes it on.</summary>
[Packet((byte)PacketTypes.PlayerAnimation, PacketDirection.Both)]
public sealed class PlayerAnimation : PacketBase
{
    public override byte Id => (byte)PacketTypes.PlayerAnimation;

    public byte PlayerSlot { get; set; }
    public float ItemRotation { get; set; }

    /// <summary>Ticks left of the swing.</summary>
    public short ItemAnimation { get; set; }

    /// <summary>Since protocol 329, where it has to be set. Null when the payload has no such field.</summary>
    public short? ItemAnimationMax { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        writer.WriteSingle(ItemRotation);
        writer.WriteInt16(ItemAnimation);
        if (ItemAnimationMax is short max)
            writer.WriteInt16(max);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        ItemRotation = reader.ReadSingle();
        ItemAnimation = reader.ReadInt16();
        ItemAnimationMax = reader.RemainingCount >= 2 ? reader.ReadInt16() : null;
    }

    public override void Reset()
    {
        PlayerSlot = 0;
        ItemRotation = 0f;
        ItemAnimation = 0;
        ItemAnimationMax = null;
    }
}
