namespace Spectre.Packets.Modules;

/// <summary>A particle effect, the server passes it on.</summary>
public sealed class NetParticlesModulePayload : NetModulePayloadBase
{
    public override ushort ModuleId => (ushort)NetModuleIds.Particles;

    /// <summary>The game's ParticleOrchestraType.</summary>
    public byte ParticleType { get; set; }

    /// <summary>In pixels.</summary>
    public float PositionX { get; set; }
    public float PositionY { get; set; }
    public float MovementX { get; set; }
    public float MovementY { get; set; }

    /// <summary>Extra data whose meaning depends on the type.</summary>
    public int UniqueInfoPiece { get; set; }
    public byte InvokingPlayerIndex { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(ParticleType);
        writer.WriteSingle(PositionX);
        writer.WriteSingle(PositionY);
        writer.WriteSingle(MovementX);
        writer.WriteSingle(MovementY);
        writer.WriteInt32(UniqueInfoPiece);
        writer.WriteByte(InvokingPlayerIndex);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        ParticleType = reader.ReadByte();
        PositionX = reader.ReadSingle();
        PositionY = reader.ReadSingle();
        MovementX = reader.ReadSingle();
        MovementY = reader.ReadSingle();
        UniqueInfoPiece = reader.ReadInt32();
        InvokingPlayerIndex = reader.ReadByte();
    }

    public override string ToString()
        => $"Particles(Type={ParticleType}, X={PositionX}, Y={PositionY})";
}
