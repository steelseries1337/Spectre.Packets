namespace Spectre.Packets.World;

[Packet((byte)PacketTypes.TimeSet, PacketDirection.ServerToClient)]
public sealed class TimeSet : PacketBase
{
    public override byte Id => (byte)PacketTypes.TimeSet;

    public bool DayTime { get; set; }
    public int Time { get; set; }
    public short SunModY { get; set; }
    public short MoonModY { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteBoolean(DayTime);
        writer.WriteInt32(Time);
        writer.WriteInt16(SunModY);
        writer.WriteInt16(MoonModY);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        DayTime = reader.ReadByte() == 1;
        Time = reader.ReadInt32();
        SunModY = reader.ReadInt16();
        MoonModY = reader.ReadInt16();
    }
}
