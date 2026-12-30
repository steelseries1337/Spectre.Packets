namespace Spectre.Packets.Connection;

/// <summary>
/// The platform account of a player. A client sends it for its own slot while joining.
/// Since protocol 329 on PC, mobile since 326.
/// </summary>
[Packet((byte)PacketTypes.PlayerPlatformInfo, PacketDirection.Both)]
public sealed class PlayerPlatformInfo : PacketBase
{
    /// <summary>One bit for each player slot.</summary>
    public const int ChatMaskLength = 32;

    public override byte Id => (byte)PacketTypes.PlayerPlatformInfo;

    public byte PlayerSlot { get; set; }

    public PlayerPlatformType Platform { get; set; } = PlayerPlatformType.PC;

    /// <summary>The account id on <see cref="Platform"/>, empty when there is none.</summary>
    public string PlayerId { get; set; } = string.Empty;

    /// <summary>The account name. Only Switch and GameCenter carry it.</summary>
    public string? PlatformExtra { get; set; }

    /// <summary>Set by the server for the host's player. Null when the payload ended before it, PC clients need it.</summary>
    public bool? IsHost { get; set; } = false;

    /// <summary>Muted players, bit n is slot n. Mobile only, null when the sender had none.</summary>
    public byte[]? ChatMask { get; set; }

    private bool CarriesSwitchExtra => Platform == PlayerPlatformType.Switch;
    private bool CarriesGameCenterExtra => Platform == PlayerPlatformType.GameCenter;

    /// <summary>The GameCenter string and the mask sit after the bool, so they force it onto the wire.</summary>
    private bool WritesHostFlag
        => IsHost.HasValue || ChatMask is not null || (CarriesGameCenterExtra && PlatformExtra is not null);

    public override void Serialize(ref PacketWriter writer)
    {
        ValidateChatMask();
        writer.WriteByte(PlayerSlot);
        writer.WriteByte((byte)Platform);
        writer.WriteString(PlayerId);
        if (CarriesSwitchExtra)
            writer.WriteString(PlatformExtra);

        if (!WritesHostFlag)
            return;

        writer.WriteBoolean(IsHost ?? false);
        if (CarriesGameCenterExtra)
            writer.WriteString(PlatformExtra);
        if (ChatMask is not null)
            writer.WriteBytes(ChatMask);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        Platform = (PlayerPlatformType)reader.ReadByte();
        PlayerId = reader.ReadString();
        PlatformExtra = CarriesSwitchExtra ? reader.ReadString() : null;

        IsHost = null;
        ChatMask = null;
        if (reader.End)
            return;

        IsHost = reader.ReadBoolean();
        if (CarriesGameCenterExtra)
            PlatformExtra = reader.ReadString();
        if (!reader.End)
            ChatMask = reader.ReadBytesToArray(ChatMaskLength);
    }

    private void ValidateChatMask()
    {
        if (ChatMask is not null && ChatMask.Length != ChatMaskLength)
            throw new InvalidOperationException($"ChatMask must be {ChatMaskLength} bytes, not {ChatMask.Length}.");
    }
}
