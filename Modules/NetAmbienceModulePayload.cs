namespace Spectre.Packets.Modules;

/// <summary>Spawns a background creature near a player.</summary>
public sealed class NetAmbienceModulePayload : NetModulePayloadBase
{
    public override ushort ModuleId => (ushort)NetModuleIds.Ambience;

    public byte PlayerId { get; set; }
    public int Seed { get; set; }

    /// <summary>0 to 18, birds, wyvern, airship and so on.</summary>
    public byte SkyEntityType { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerId);
        writer.WriteInt32(Seed);
        writer.WriteByte(SkyEntityType);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerId = reader.ReadByte();
        Seed = reader.ReadInt32();
        SkyEntityType = reader.ReadByte();
    }

    public override string ToString()
        => $"Ambience(Player={PlayerId}, Seed={Seed}, Type={SkyEntityType})";
}
