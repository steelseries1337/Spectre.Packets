using Spectre.Packets.Types;

namespace Spectre.Packets.Npc;

/// <summary>The full state of one NPC slot.</summary>
[Packet((byte)PacketTypes.NpcUpdate, PacketDirection.ServerToClient)]
public sealed class NpcUpdate : PacketBase
{
    public override byte Id => (byte)PacketTypes.NpcUpdate;

    public byte NpcIndex { get; set; }

    /// <summary>Counts how often the slot was reused, a new value rebuilds the NPC. Since protocol 325.</summary>
    public byte Generation { get; set; }

    /// <summary>Top left of the NPC plus an anchor times its size, the anchor is zero for all but King Slime.</summary>
    public float PositionX { get; set; }
    public float PositionY { get; set; }
    public float VelocityX { get; set; }
    public float VelocityY { get; set; }
    public ushort Target { get; set; }

    public int Direction { get; set; } = 1;
    public int DirectionY { get; set; } = 1;
    public int SpriteDirection { get; set; } = 1;

    /// <summary>The life is left out, the client takes the maximum.</summary>
    public bool FullLife { get; set; }

    public bool[] HasAi { get; set; } = new bool[4];
    public float[] Ai { get; set; } = new float[4];

    /// <summary>Sent when the NPC is scaled for more than one player.</summary>
    public bool HasPlayerCount { get; set; }
    public byte? PlayerCount { get; set; }

    public bool SpawnedFromStatue { get; set; }

    public bool HasStrengthMultiplier { get; set; }
    public float StrengthMultiplier { get; set; } = 1f;

    /// <summary>The client creates the NPC anew, even with the same generation.</summary>
    public bool ForceReset { get; set; }

    public bool ShimmerTransparent { get; set; }

    public short NpcNetId { get; set; }

    /// <summary>Zero or less removes the NPC.</summary>
    public int Life { get; set; }

    public byte ReleaseOwner { get; set; } = 255;

    /// <summary><see cref="ReleaseOwner"/> is sent only for NPCs that can be caught.</summary>
    public bool HasReleaseOwner { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(NpcIndex);
        writer.WriteByte(Generation);
        writer.WriteSingle(PositionX);
        writer.WriteSingle(PositionY);
        writer.WriteSingle(VelocityX);
        writer.WriteSingle(VelocityY);
        writer.WriteUInt16(Target);

        BitsByte flags1 = 0;
        flags1[0] = Direction == 1;
        flags1[1] = DirectionY == 1;
        for (int i = 0; i < 4; i++)
            flags1[i + 2] = HasAi[i];
        flags1[6] = SpriteDirection == 1;
        flags1[7] = FullLife;
        flags1.Write(ref writer);

        BitsByte flags2 = 0;
        flags2[0] = HasPlayerCount;
        flags2[1] = SpawnedFromStatue;
        flags2[2] = HasStrengthMultiplier;
        flags2[3] = ForceReset;
        flags2[4] = ShimmerTransparent;
        flags2.Write(ref writer);

        for (int i = 0; i < 4; i++)
        {
            if (HasAi[i])
                writer.WriteSingle(Ai[i]);
        }

        writer.WriteInt16(NpcNetId);

        if (HasPlayerCount)
            writer.WriteByte(PlayerCount ?? 0);

        if (HasStrengthMultiplier)
            writer.WriteSingle(StrengthMultiplier);

        if (!FullLife)
            WriteLife(ref writer);

        if (HasReleaseOwner)
            writer.WriteByte(ReleaseOwner);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        NpcIndex = reader.ReadByte();
        Generation = reader.ReadByte();
        PositionX = reader.ReadSingle();
        PositionY = reader.ReadSingle();
        VelocityX = reader.ReadSingle();
        VelocityY = reader.ReadSingle();
        Target = reader.ReadUInt16();

        BitsByte flags1 = BitsByte.Read(ref reader);
        BitsByte flags2 = BitsByte.Read(ref reader);

        Direction = flags1[0] ? 1 : -1;
        DirectionY = flags1[1] ? 1 : -1;
        SpriteDirection = flags1[6] ? 1 : -1;
        FullLife = flags1[7];

        for (int i = 0; i < 4; i++)
        {
            HasAi[i] = flags1[i + 2];
            Ai[i] = HasAi[i] ? reader.ReadSingle() : 0f;
        }

        HasPlayerCount = flags2[0];
        SpawnedFromStatue = flags2[1];
        HasStrengthMultiplier = flags2[2];
        ForceReset = flags2[3];
        ShimmerTransparent = flags2[4];

        NpcNetId = reader.ReadInt16();

        PlayerCount = HasPlayerCount ? reader.ReadByte() : null;
        StrengthMultiplier = HasStrengthMultiplier ? reader.ReadSingle() : 1f;

        Life = FullLife ? 0 : ReadLife(ref reader);

        HasReleaseOwner = !reader.End;
        ReleaseOwner = HasReleaseOwner ? reader.ReadByte() : byte.MaxValue;
    }

    public override void Reset()
    {
        NpcIndex = 0;
        Generation = 0;
        PositionX = 0f;
        PositionY = 0f;
        VelocityX = 0f;
        VelocityY = 0f;
        Target = 0;

        Direction = 1;
        DirectionY = 1;
        SpriteDirection = 1;
        FullLife = false;

        // Deserialize fills exactly four slots, a replaced array of another size would break it.
        if (HasAi.Length != 4)
            HasAi = new bool[4];
        else
            Array.Clear(HasAi);

        if (Ai.Length != 4)
            Ai = new float[4];
        else
            Array.Clear(Ai);

        HasPlayerCount = false;
        PlayerCount = null;
        SpawnedFromStatue = false;
        HasStrengthMultiplier = false;
        StrengthMultiplier = 1f;
        ForceReset = false;
        ShimmerTransparent = false;

        NpcNetId = 0;
        Life = 0;

        ReleaseOwner = 255;
        HasReleaseOwner = false;
    }

    private void WriteLife(ref PacketWriter writer)
    {
        switch (Life)
        {
            case >= sbyte.MinValue and <= sbyte.MaxValue:
                writer.WriteByte(sizeof(sbyte));
                writer.WriteSByte((sbyte)Life);
                break;

            case >= short.MinValue and <= short.MaxValue:
                writer.WriteByte(sizeof(short));
                writer.WriteInt16((short)Life);
                break;

            default:
                writer.WriteByte(sizeof(int));
                writer.WriteInt32(Life);
                break;
        }
    }

    private static int ReadLife(ref PacketReader reader) => reader.ReadByte() switch
    {
        sizeof(short) => reader.ReadInt16(),
        sizeof(int) => reader.ReadInt32(),
        _ => reader.ReadSByte(),
    };
}
