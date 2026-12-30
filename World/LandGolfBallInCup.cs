namespace Spectre.Packets.World;

/// <summary>A golf ball went into a cup.</summary>
[Packet((byte)PacketTypes.LandGolfBallInCup, PacketDirection.Both)]
public sealed class LandGolfBallInCup : PacketBase
{
    public override byte Id => (byte)PacketTypes.LandGolfBallInCup;

    public byte PlayerSlot { get; set; }

    /// <summary>In tiles.</summary>
    public ushort CupX { get; set; }
    public ushort CupY { get; set; }
    public ushort ShotsTaken { get; set; }

    /// <summary>Not a par: the projectile type of the golf ball.</summary>
    public ushort Par { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        writer.WriteUInt16(CupX);
        writer.WriteUInt16(CupY);
        writer.WriteUInt16(ShotsTaken);
        writer.WriteUInt16(Par);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        CupX = reader.ReadUInt16();
        CupY = reader.ReadUInt16();
        ShotsTaken = reader.ReadUInt16();
        Par = reader.ReadUInt16();
    }
}
