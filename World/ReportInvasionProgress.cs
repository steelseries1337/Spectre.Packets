namespace Spectre.Packets.World;

/// <summary>The invasion progress bar.</summary>
[Packet((byte)PacketTypes.ReportInvasionProgress, PacketDirection.ServerToClient)]
public sealed class ReportInvasionProgress : PacketBase
{
    public override byte Id => (byte)PacketTypes.ReportInvasionProgress;

    /// <summary>Despite the name, the progress so far.</summary>
    public int CurrentWave { get; set; }

    /// <summary>Despite the name, the progress at which the bar is full.</summary>
    public int CurrentProgress { get; set; }

    public sbyte IconId { get; set; }

    /// <summary>Despite the name, the wave number.</summary>
    public sbyte IconProgress { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt32(CurrentWave);
        writer.WriteInt32(CurrentProgress);
        writer.WriteSByte(IconId);
        writer.WriteSByte(IconProgress);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        CurrentWave = reader.ReadInt32();
        CurrentProgress = reader.ReadInt32();
        IconId = reader.ReadSByte();
        IconProgress = reader.ReadSByte();
    }
}
