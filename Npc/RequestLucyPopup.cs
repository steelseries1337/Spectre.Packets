namespace Spectre.Packets.Npc;

/// <summary>A line said by Lucy the Axe. The server passes it to the other players.</summary>
[Packet((byte)PacketTypes.RequestLucyPopup, PacketDirection.Both)]
public sealed class RequestLucyPopup : PacketBase
{
    public override byte Id => (byte)PacketTypes.RequestLucyPopup;

    public byte MessageSource { get; set; }
    public byte SubjectId { get; set; }
    public float VelocityX { get; set; }
    public float VelocityY { get; set; }

    /// <summary>In pixels.</summary>
    public int PositionX { get; set; }
    public int PositionY { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(MessageSource);
        writer.WriteByte(SubjectId);
        writer.WriteSingle(VelocityX);
        writer.WriteSingle(VelocityY);
        writer.WriteInt32(PositionX);
        writer.WriteInt32(PositionY);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        MessageSource = reader.ReadByte();
        SubjectId = reader.ReadByte();
        VelocityX = reader.ReadSingle();
        VelocityY = reader.ReadSingle();
        PositionX = reader.ReadInt32();
        PositionY = reader.ReadInt32();
    }
}
