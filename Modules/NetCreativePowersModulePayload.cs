namespace Spectre.Packets.Modules;

/// <summary>A journey mode power. What follows the id depends on the power.</summary>
public sealed class NetCreativePowersModulePayload : NetModulePayloadBase
{
    public override ushort ModuleId => (ushort)NetModuleIds.CreativePowers;

    /// <summary>A <see cref="CreativePowerId"/>. Unknown ids cannot be read.</summary>
    public ushort PowerId { get; set; }
    public PerPlayerTogglePowerMessageType PerPlayerToggleMessageType { get; set; }

    /// <summary>Only for <see cref="PerPlayerTogglePowerMessageType.SyncEveryone"/>.</summary>
    public bool[] PlayerStates { get; } = new bool[255];
    public byte PlayerSlot { get; set; }
    public bool Enabled { get; set; }

    /// <summary>Position of the slider, 0 to 1.</summary>
    public float SliderValue { get; set; }

    public CreativePowerPayloadKind PayloadKind => ResolvePayloadKind(PowerId);

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteUInt16(PowerId);

        switch (PayloadKind)
        {
            case CreativePowerPayloadKind.SharedButton:
                break;

            case CreativePowerPayloadKind.SharedToggle:
                writer.WriteBoolean(Enabled);
                break;

            case CreativePowerPayloadKind.SharedSlider:
                writer.WriteSingle(SliderValue);
                break;

            case CreativePowerPayloadKind.PerPlayerSlider:
                writer.WriteByte(PlayerSlot);
                writer.WriteSingle(SliderValue);
                break;

            case CreativePowerPayloadKind.PerPlayerToggle:
                writer.WriteByte((byte)PerPlayerToggleMessageType);
                if (PerPlayerToggleMessageType == PerPlayerTogglePowerMessageType.SyncEveryone)
                {
                    WritePackedPlayerStates(ref writer);
                }
                else
                {
                    writer.WriteByte(PlayerSlot);
                    writer.WriteBoolean(Enabled);
                }
                break;
        }
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PowerId = reader.ReadUInt16();
        ResetState();

        switch (PayloadKind)
        {
            case CreativePowerPayloadKind.SharedButton:
                reader.EnsureFullyConsumed();
                break;

            case CreativePowerPayloadKind.SharedToggle:
                EnsurePayloadLength(ref reader, 1);
                Enabled = reader.ReadBoolean();
                break;

            case CreativePowerPayloadKind.SharedSlider:
                EnsurePayloadLength(ref reader, 4);
                SliderValue = reader.ReadSingle();
                break;

            case CreativePowerPayloadKind.PerPlayerSlider:
                EnsurePayloadLength(ref reader, 5);
                PlayerSlot = reader.ReadByte();
                SliderValue = reader.ReadSingle();
                break;

            case CreativePowerPayloadKind.PerPlayerToggle:
                PerPlayerToggleMessageType = (PerPlayerTogglePowerMessageType)reader.ReadByte();
                switch (PerPlayerToggleMessageType)
                {
                    case PerPlayerTogglePowerMessageType.SyncEveryone:
                        EnsurePayloadLength(ref reader, 32);
                        ReadPackedPlayerStates(ref reader);
                        break;

                    case PerPlayerTogglePowerMessageType.SyncOnePlayer:
                        EnsurePayloadLength(ref reader, 2);
                        PlayerSlot = reader.ReadByte();
                        Enabled = reader.ReadBoolean();
                        break;

                    default:
                        throw new InvalidDataException($"Unknown toggle message type: {(byte)PerPlayerToggleMessageType}.");
                }
                break;
        }
    }

    public override string ToString()
        => $"CreativePowers(PowerId={PowerId}, Kind={PayloadKind})";

    private void ResetState()
    {
        Array.Clear(PlayerStates);
        PerPlayerToggleMessageType = PerPlayerTogglePowerMessageType.SyncOnePlayer;
        PlayerSlot = 0;
        Enabled = false;
        SliderValue = 0f;
    }

    private void WritePackedPlayerStates(ref PacketWriter writer)
    {
        for (int i = 0; i < 32; i++)
        {
            byte packed = 0;
            for (int bit = 0; bit < 8; bit++)
            {
                int index = i * 8 + bit;
                if (index < PlayerStates.Length && PlayerStates[index])
                    packed |= (byte)(1 << bit);
            }

            writer.WriteByte(packed);
        }
    }

    private void ReadPackedPlayerStates(ref PacketReader reader)
    {
        for (int i = 0; i < 32; i++)
        {
            byte packed = reader.ReadByte();
            for (int bit = 0; bit < 8; bit++)
            {
                int index = i * 8 + bit;
                if (index >= PlayerStates.Length)
                    break;

                PlayerStates[index] = (packed & (1 << bit)) != 0;
            }
        }
    }

    private static CreativePowerPayloadKind ResolvePayloadKind(ushort powerId) => (CreativePowerId)powerId switch
    {
        CreativePowerId.StartDayImmediately
            or CreativePowerId.StartNoonImmediately
            or CreativePowerId.StartNightImmediately
            or CreativePowerId.StartMidnightImmediately => CreativePowerPayloadKind.SharedButton,

        CreativePowerId.FreezeTime
            or CreativePowerId.FreezeRain
            or CreativePowerId.FreezeWindDirectionAndStrength
            or CreativePowerId.StopBiomeSpread => CreativePowerPayloadKind.SharedToggle,

        CreativePowerId.ModifyWindDirectionAndStrength
            or CreativePowerId.ModifyRain
            or CreativePowerId.ModifyTimeRate
            or CreativePowerId.DifficultySlider => CreativePowerPayloadKind.SharedSlider,

        CreativePowerId.Godmode
            or CreativePowerId.FarPlacementRange => CreativePowerPayloadKind.PerPlayerToggle,

        CreativePowerId.SpawnRateSlider => CreativePowerPayloadKind.PerPlayerSlider,
        _ => throw new InvalidDataException($"Unknown creative power id: {powerId}.")
    };

    private void EnsurePayloadLength(ref PacketReader reader, int expected)
    {
        if (reader.RemainingCount != expected)
            throw new InvalidDataException($"Creative power {PowerId} needs {expected} bytes, not {reader.RemainingCount}.");
    }
}
