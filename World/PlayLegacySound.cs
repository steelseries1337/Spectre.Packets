using Spectre.Packets.Types;

namespace Spectre.Packets.World;

/// <summary>Plays a sound at a point, in pixels.</summary>
[Packet((byte)PacketTypes.PlayLegacySound, PacketDirection.ServerToClient)]
public sealed class PlayLegacySound : PacketBase
{
    public override byte Id => (byte)PacketTypes.PlayLegacySound;

    public float X { get; set; }
    public float Y { get; set; }
    public ushort SoundIndex { get; set; }

    /// <summary>Bit 0 sends <see cref="Style"/>, bit 1 <see cref="VolumeScale"/>, bit 2 <see cref="PitchOffset"/>.</summary>
    public BitsByte Flags { get; set; }
    public int Style { get; set; }
    public float VolumeScale { get; set; }
    public float PitchOffset { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteSingle(X);
        writer.WriteSingle(Y);
        writer.WriteUInt16(SoundIndex);
        Flags.Write(ref writer);

        if (Flags[0])
            writer.WriteInt32(Style);

        if (Flags[1])
            writer.WriteSingle(VolumeScale);

        if (Flags[2])
            writer.WriteSingle(PitchOffset);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        X = reader.ReadSingle();
        Y = reader.ReadSingle();
        SoundIndex = reader.ReadUInt16();
        Flags = BitsByte.Read(ref reader);
        Style = Flags[0] ? reader.ReadInt32() : 0;
        VolumeScale = Flags[1] ? reader.ReadSingle() : 0f;
        PitchOffset = Flags[2] ? reader.ReadSingle() : 0f;
    }
}
