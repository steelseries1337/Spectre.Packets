using Spectre.Packets.Types;

namespace Spectre.Packets;

/// <summary>An item lying in the world: packets 21 and 90, and 145 and 148 before protocol 325.</summary>
public abstract class WorldItemSyncPacketBase : PacketBase
{
    private const int NoGrabDelayBit = 0;
    private const int UnnamedBit = 1;
    private const int ShimmerBit = 2;
    private const int EnemyTakeDelayBit = 3;

    public short ItemIndex { get; set; }
    public float PositionX { get; set; }
    public float PositionY { get; set; }
    public float VelocityX { get; set; }
    public float VelocityY { get; set; }
    public short Stack { get; set; }
    public byte Prefix { get; set; }
    public BitsByte Flags { get; set; }
    public short ItemType { get; set; }

    /// <summary>On the wire only with <see cref="HasShimmerData"/>.</summary>
    public bool Shimmered { get; set; }

    /// <summary>On the wire only with <see cref="HasShimmerData"/>.</summary>
    public float ShimmerTime { get; set; }

    /// <summary>On the wire only with <see cref="HasEnemyTakeDelay"/>.</summary>
    public byte EnemyTakeDelay { get; set; }

    public bool NoGrabDelay
    {
        get => Flags[NoGrabDelayBit];
        set => Flags = Flags.With(NoGrabDelayBit, value);
    }

    public bool HasFlag1
    {
        get => Flags[UnnamedBit];
        set => Flags = Flags.With(UnnamedBit, value);
    }

    public bool HasShimmerData
    {
        get => Flags[ShimmerBit];
        set => Flags = Flags.With(ShimmerBit, value);
    }

    public bool HasEnemyTakeDelay
    {
        get => Flags[EnemyTakeDelayBit];
        set => Flags = Flags.With(EnemyTakeDelayBit, value);
    }

    protected virtual bool SupportsShimmerData => HasShimmerData;

    protected virtual bool SupportsEnemyTakeDelay => HasEnemyTakeDelay;

    public override void Serialize(ref PacketWriter writer)
    {
        WriteItem(ref writer, Flags);

        if (SupportsShimmerData)
        {
            writer.WriteBoolean(Shimmered);
            writer.WriteSingle(ShimmerTime);
        }

        if (SupportsEnemyTakeDelay)
            writer.WriteByte(EnemyTakeDelay);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        ReadItem(ref reader);

        if (SupportsShimmerData)
        {
            Shimmered = reader.ReadBoolean();
            ShimmerTime = reader.ReadSingle();
        }

        if (SupportsEnemyTakeDelay)
            EnemyTakeDelay = reader.ReadByte();
    }

    /// <summary>Writes the layout of protocols 315 to 324: no shimmer data and no enemy take delay.</summary>
    public void SerializeLegacy(ref PacketWriter writer)
        => WriteItem(ref writer, Flags.With(ShimmerBit, false).With(EnemyTakeDelayBit, false));

    /// <summary>Reads the layout of protocols 315 to 324.</summary>
    public void DeserializeLegacy(ref PacketReader reader) => ReadItem(ref reader);

    public override void Reset()
    {
        ItemIndex = 0;
        PositionX = 0f;
        PositionY = 0f;
        VelocityX = 0f;
        VelocityY = 0f;
        Stack = 0;
        Prefix = 0;
        Flags = default;
        ItemType = 0;
        ClearTail();
    }

    private void WriteItem(ref PacketWriter writer, BitsByte flags)
    {
        writer.WriteInt16(ItemIndex);
        writer.WriteSingle(PositionX);
        writer.WriteSingle(PositionY);
        writer.WriteSingle(VelocityX);
        writer.WriteSingle(VelocityY);
        writer.WriteInt16(Stack);
        writer.WriteByte(Prefix);
        flags.Write(ref writer);
        writer.WriteInt16(ItemType);
    }

    private void ReadItem(ref PacketReader reader)
    {
        ItemIndex = reader.ReadInt16();
        PositionX = reader.ReadSingle();
        PositionY = reader.ReadSingle();
        VelocityX = reader.ReadSingle();
        VelocityY = reader.ReadSingle();
        Stack = reader.ReadInt16();
        Prefix = reader.ReadByte();
        Flags = reader.ReadByte();
        ItemType = reader.ReadInt16();
        ClearTail();
    }

    private void ClearTail()
    {
        Shimmered = false;
        ShimmerTime = 0f;
        EnemyTakeDelay = 0;
    }
}
