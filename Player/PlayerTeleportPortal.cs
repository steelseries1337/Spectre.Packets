namespace Spectre.Packets.Player;

/// <summary>A player went through a portal. The server passes it on.</summary>
[Packet((byte)PacketTypes.PlayerTeleportPortal, PacketDirection.Both)]
public sealed class PlayerTeleportPortal : PacketBase
{
    public override byte Id => (byte)PacketTypes.PlayerTeleportPortal;

    public byte PlayerSlot { get; set; }

    /// <summary>Color of the portal the player came out of.</summary>
    public short PortalColorIndex { get; set; }
    public float PositionX { get; set; }
    public float PositionY { get; set; }
    public float VelocityX { get; set; }
    public float VelocityY { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        writer.WriteInt16(PortalColorIndex);
        writer.WriteSingle(PositionX);
        writer.WriteSingle(PositionY);
        writer.WriteSingle(VelocityX);
        writer.WriteSingle(VelocityY);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        PortalColorIndex = reader.ReadInt16();
        PositionX = reader.ReadSingle();
        PositionY = reader.ReadSingle();
        VelocityX = reader.ReadSingle();
        VelocityY = reader.ReadSingle();
    }
}
