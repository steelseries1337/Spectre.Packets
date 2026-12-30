namespace Spectre.Packets.Modules;

/// <summary>A kite or critter tied to an anchor. The fields used depend on the kind.</summary>
public sealed class NetLeashedEntityModulePayload : NetModulePayloadBase
{
    public override ushort ModuleId => (ushort)NetModuleIds.LeashedEntity;

    public LeashedEntityMessageType MessageType { get; set; }
    public int Slot { get; set; }

    /// <summary>A <see cref="LeashedEntityNetworkType"/>.</summary>
    public int EntityType { get; set; }

    /// <summary>Tile of the anchor, only in a full sync.</summary>
    public short AnchorX { get; set; }
    public short AnchorY { get; set; }

    /// <summary>Kites only, full sync.</summary>
    public int ProjectileType { get; set; }
    public float PositionX { get; set; }
    public float PositionY { get; set; }
    public float VelocityX { get; set; }
    public float VelocityY { get; set; }

    /// <summary>Kites only, sent with 256 steps to a turn.</summary>
    public float Rotation { get; set; }
    public float WindTarget { get; set; }
    public float CloudAlpha { get; set; }
    public float TimeCounter { get; set; }

    /// <summary>Critters only, full sync.</summary>
    public int NpcType { get; set; }
    public float SizeX { get; set; }
    public float SizeY { get; set; }

    /// <summary>Critters: pixels from the anchor.</summary>
    public float RelativePositionX { get; set; }
    public float RelativePositionY { get; set; }
    public bool DirectionIsPositive { get; set; }
    public uint RandomState { get; set; }
    public short WaitTime { get; set; }
    public byte CritterState { get; set; }

    /// <summary>Target tile, relative to the anchor.</summary>
    public sbyte TargetOffsetX { get; set; }
    public sbyte TargetOffsetY { get; set; }
    public byte ButterflyVariant { get; set; }
    public byte ShimmerFlyOldPositionsLength { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte((byte)MessageType);
        writer.Write7BitEncodedInt(Slot);

        switch (MessageType)
        {
            case LeashedEntityMessageType.FullSync:
                writer.Write7BitEncodedInt(EntityType);
                writer.WriteInt16(AnchorX);
                writer.WriteInt16(AnchorY);
                SerializeEntityData(ref writer, full: true);
                break;

            case LeashedEntityMessageType.PartialSync:
                writer.Write7BitEncodedInt(EntityType);
                SerializeEntityData(ref writer, full: false);
                break;

            case LeashedEntityMessageType.Remove:
                break;
        }
    }

    public override void Deserialize(ref PacketReader reader)
    {
        MessageType = (LeashedEntityMessageType)reader.ReadByte();
        Slot = reader.Read7BitEncodedInt();

        switch (MessageType)
        {
            case LeashedEntityMessageType.FullSync:
                EntityType = reader.Read7BitEncodedInt();
                AnchorX = reader.ReadInt16();
                AnchorY = reader.ReadInt16();
                DeserializeEntityData(ref reader, full: true);
                break;

            case LeashedEntityMessageType.PartialSync:
                EntityType = reader.Read7BitEncodedInt();
                DeserializeEntityData(ref reader, full: false);
                break;

            case LeashedEntityMessageType.Remove:
                ResetEntityState();
                break;
        }
    }

    public static NetLeashedEntityModulePayload CreateRemove(int slot) => new()
    {
        MessageType = LeashedEntityMessageType.Remove,
        Slot = slot
    };

    public override string ToString()
        => $"LeashedEntity(Type={MessageType}, Slot={Slot}, EntityType={EntityType})";

    private void SerializeEntityData(ref PacketWriter writer, bool full)
    {
        if (IsKiteType(EntityType))
        {
            SerializeKite(ref writer, full);
            return;
        }

        if (IsCritterType(EntityType))
        {
            SerializeCritter(ref writer, full);
            return;
        }

        throw new InvalidDataException($"Unknown leashed entity type: {EntityType}.");
    }

    private void DeserializeEntityData(ref PacketReader reader, bool full)
    {
        ResetEntityState();

        if (IsKiteType(EntityType))
        {
            DeserializeKite(ref reader, full);
            reader.EnsureFullyConsumed();
            return;
        }

        if (IsCritterType(EntityType))
        {
            DeserializeCritter(ref reader, full);
            reader.EnsureFullyConsumed();
            return;
        }

        throw new InvalidDataException($"Unknown leashed entity type: {EntityType}.");
    }

    private void SerializeKite(ref PacketWriter writer, bool full)
    {
        if (full)
            writer.Write7BitEncodedInt(ProjectileType);

        writer.WriteSingle(PositionX);
        writer.WriteSingle(PositionY);
        WriteHalfPair(ref writer, VelocityX, VelocityY);
        writer.WriteByte(PackRotation(Rotation));
        writer.WriteSingle(WindTarget);
        writer.WriteSingle(CloudAlpha);
        writer.WriteSingle(TimeCounter);
    }

    private void DeserializeKite(ref PacketReader reader, bool full)
    {
        if (full)
            ProjectileType = reader.Read7BitEncodedInt();

        PositionX = reader.ReadSingle();
        PositionY = reader.ReadSingle();
        (VelocityX, VelocityY) = ReadHalfPair(ref reader);
        Rotation = UnpackRotation(reader.ReadByte());
        WindTarget = reader.ReadSingle();
        CloudAlpha = reader.ReadSingle();
        TimeCounter = reader.ReadSingle();
    }

    private void SerializeCritter(ref PacketWriter writer, bool full)
    {
        if (full)
        {
            writer.Write7BitEncodedInt(NpcType);
            writer.WriteSingle(SizeX);
            writer.WriteSingle(SizeY);
        }

        WriteHalfPair(ref writer, RelativePositionX, RelativePositionY);
        writer.WriteBoolean(DirectionIsPositive);
        writer.WriteUInt32(RandomState);
        writer.WriteInt16(WaitTime);
        writer.WriteByte(CritterState);
        writer.WriteSByte(TargetOffsetX);
        writer.WriteSByte(TargetOffsetY);

        if (full && EntityType == (int)LeashedEntityNetworkType.NormalButterflyCritter)
            writer.WriteByte(ButterflyVariant);

        if (full && EntityType == (int)LeashedEntityNetworkType.ShimmerFlyCritter)
            writer.WriteByte(ShimmerFlyOldPositionsLength);
    }

    private void DeserializeCritter(ref PacketReader reader, bool full)
    {
        if (full)
        {
            NpcType = reader.Read7BitEncodedInt();
            SizeX = reader.ReadSingle();
            SizeY = reader.ReadSingle();
        }

        (RelativePositionX, RelativePositionY) = ReadHalfPair(ref reader);
        DirectionIsPositive = reader.ReadBoolean();
        RandomState = reader.ReadUInt32();
        WaitTime = reader.ReadInt16();
        CritterState = reader.ReadByte();
        TargetOffsetX = reader.ReadSByte();
        TargetOffsetY = reader.ReadSByte();

        if (full && EntityType == (int)LeashedEntityNetworkType.NormalButterflyCritter)
            ButterflyVariant = reader.ReadByte();

        if (full && EntityType == (int)LeashedEntityNetworkType.ShimmerFlyCritter)
            ShimmerFlyOldPositionsLength = reader.ReadByte();
    }

    private void ResetEntityState()
    {
        ProjectileType = 0;
        PositionX = 0f;
        PositionY = 0f;
        VelocityX = 0f;
        VelocityY = 0f;
        Rotation = 0f;
        WindTarget = 0f;
        CloudAlpha = 0f;
        TimeCounter = 0f;
        NpcType = 0;
        SizeX = 0f;
        SizeY = 0f;
        RelativePositionX = 0f;
        RelativePositionY = 0f;
        DirectionIsPositive = false;
        RandomState = 0;
        WaitTime = 0;
        CritterState = 0;
        TargetOffsetX = 0;
        TargetOffsetY = 0;
        ButterflyVariant = 0;
        ShimmerFlyOldPositionsLength = 0;
    }

    private static bool IsKiteType(int entityType)
        => entityType == (int)LeashedEntityNetworkType.Kite;

    private static bool IsCritterType(int entityType)
        => entityType >= (int)LeashedEntityNetworkType.WalkerCritter &&
           entityType <= (int)LeashedEntityNetworkType.WaterStriderCritter;

    private static void WriteHalfPair(ref PacketWriter writer, float x, float y)
    {
        writer.WriteInt16(BitConverter.HalfToInt16Bits((Half)x));
        writer.WriteInt16(BitConverter.HalfToInt16Bits((Half)y));
    }

    private static (float X, float Y) ReadHalfPair(ref PacketReader reader)
    {
        Half x = BitConverter.Int16BitsToHalf(reader.ReadInt16());
        Half y = BitConverter.Int16BitsToHalf(reader.ReadInt16());
        return ((float)x, (float)y);
    }

    // Rounded where the game cuts off, or some values that were read would be written one step lower.
    private static byte PackRotation(float rotation) => unchecked((byte)(int)Math.Round(rotation * 256 / Math.Tau));

    private static float UnpackRotation(byte value) => (float)(value * Math.Tau / 256);
}
