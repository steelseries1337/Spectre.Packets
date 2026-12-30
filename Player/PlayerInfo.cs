using Spectre.Packets.Types;

namespace Spectre.Packets.Player;

/// <summary>Name and appearance of a player. The server passes it on, and kicks a bad name or difficulty.</summary>
[Packet((byte)PacketTypes.PlayerInfo, PacketDirection.Both)]
public sealed class PlayerInfo : PacketBase
{
    public override byte Id => (byte)PacketTypes.PlayerInfo;

    public byte PlayerSlot { get; set; }

    public byte SkinVariant { get; set; }

    /// <summary>1 to 4, the receiver clamps it.</summary>
    public byte VoiceVariant { get; set; } = 1;

    /// <summary>-1 to 1, the receiver clamps it.</summary>
    public float VoicePitchOffset { get; set; }

    /// <summary>228 and above become 0.</summary>
    public byte Hair { get; set; }

    /// <summary>At most 20 characters.</summary>
    public string Name { get; set; } = string.Empty;
    public byte HairDye { get; set; }

    /// <summary>Bit n hides the accessory in slot n.</summary>
    public BitsByte HideVisuals1 { get; set; }

    /// <summary>Bits 8 and up of the same mask.</summary>
    public BitsByte HideVisuals2 { get; set; }

    /// <summary>Bit 0 hides the pet, bit 1 the light pet.</summary>
    public byte HideMisc { get; set; }

    public Color3 HairColor { get; set; } = new(215, 90, 55);
    public Color3 SkinColor { get; set; } = new(255, 125, 90);
    public Color3 EyeColor { get; set; } = new(105, 90, 75);
    public Color3 ShirtColor { get; set; } = new(175, 165, 140);
    public Color3 UnderShirtColor { get; set; } = new(160, 180, 215);
    public Color3 PantsColor { get; set; } = new(255, 230, 175);
    public Color3 ShoeColor { get; set; } = new(160, 105, 60);

    /// <summary>Bit 0 mediumcore, 1 hardcore, 2 extra accessory slot, 3 journey.</summary>
    public BitsByte DifficultyFlags { get; set; }

    /// <summary>Biome torches and super cart, see the properties below.</summary>
    public BitsByte TorchFlags { get; set; }

    /// <summary>Permanent upgrades, see the properties below.</summary>
    public BitsByte ExtraFlags1 { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        writer.WriteByte(SkinVariant);
        writer.WriteByte(VoiceVariant);
        writer.WriteSingle(VoicePitchOffset);
        writer.WriteByte(Hair);
        writer.WriteString(Name);
        writer.WriteByte(HairDye);

        HideVisuals1.Write(ref writer);
        HideVisuals2.Write(ref writer);

        writer.WriteByte(HideMisc);
        HairColor.Write(ref writer);
        SkinColor.Write(ref writer);
        EyeColor.Write(ref writer);
        ShirtColor.Write(ref writer);
        UnderShirtColor.Write(ref writer);
        PantsColor.Write(ref writer);
        ShoeColor.Write(ref writer);

        DifficultyFlags.Write(ref writer);
        TorchFlags.Write(ref writer);
        ExtraFlags1.Write(ref writer);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        SkinVariant = reader.ReadByte();
        VoiceVariant = reader.ReadByte();
        VoicePitchOffset = reader.ReadSingle();
        Hair = reader.ReadByte();
        Name = reader.ReadString();
        HairDye = reader.ReadByte();

        HideVisuals1 = BitsByte.Read(ref reader);
        HideVisuals2 = BitsByte.Read(ref reader);

        HideMisc = reader.ReadByte();
        HairColor = Color3.Read(ref reader);
        SkinColor = Color3.Read(ref reader);
        EyeColor = Color3.Read(ref reader);
        ShirtColor = Color3.Read(ref reader);
        UnderShirtColor = Color3.Read(ref reader);
        PantsColor = Color3.Read(ref reader);
        ShoeColor = Color3.Read(ref reader);

        DifficultyFlags = BitsByte.Read(ref reader);
        TorchFlags = BitsByte.Read(ref reader);
        ExtraFlags1 = BitsByte.Read(ref reader);
    }

    public override void Reset()
    {
        PlayerSlot = 0;
        SkinVariant = 0;
        VoiceVariant = 1;
        VoicePitchOffset = 0f;
        Hair = 0;
        Name = string.Empty;
        HairDye = 0;
        HideVisuals1 = default;
        HideVisuals2 = default;
        HideMisc = 0;
        HairColor = new(215, 90, 55);
        SkinColor = new(255, 125, 90);
        EyeColor = new(105, 90, 75);
        ShirtColor = new(175, 165, 140);
        UnderShirtColor = new(160, 180, 215);
        PantsColor = new(255, 230, 175);
        ShoeColor = new(160, 105, 60);
        DifficultyFlags = default;
        TorchFlags = default;
        ExtraFlags1 = default;
    }

    /// <summary>0 softcore, 1 mediumcore, 2 hardcore, 3 journey.</summary>
    public byte GetDifficulty()
    {
        if (DifficultyFlags[3])
            return 3;
        if (DifficultyFlags[1])
            return 2;
        if (DifficultyFlags[0])
            return 1;
        return 0;
    }

    public void SetDifficulty(byte difficulty, bool extraAccessory)
    {
        BitsByte flags = 0;
        flags[0] = difficulty == 1;
        flags[1] = difficulty == 2;
        flags[2] = extraAccessory;
        flags[3] = difficulty == 3;
        DifficultyFlags = flags;
    }

    public bool ExtraAccessory
    {
        get => DifficultyFlags[2];
        set => DifficultyFlags = DifficultyFlags.With(2, value);
    }

    public bool UsingBiomeTorches
    {
        get => TorchFlags[0];
        set => TorchFlags = TorchFlags.With(0, value);
    }

    public bool HappyFunTorchTime
    {
        get => TorchFlags[1];
        set => TorchFlags = TorchFlags.With(1, value);
    }

    public bool UnlockedBiomeTorches
    {
        get => TorchFlags[2];
        set => TorchFlags = TorchFlags.With(2, value);
    }

    public bool UnlockedSuperCart
    {
        get => TorchFlags[3];
        set => TorchFlags = TorchFlags.With(3, value);
    }

    public bool EnabledSuperCart
    {
        get => TorchFlags[4];
        set => TorchFlags = TorchFlags.With(4, value);
    }

    public bool UsedAegisCrystal
    {
        get => ExtraFlags1[0];
        set => ExtraFlags1 = ExtraFlags1.With(0, value);
    }

    public bool UsedAegisFruit
    {
        get => ExtraFlags1[1];
        set => ExtraFlags1 = ExtraFlags1.With(1, value);
    }

    public bool UsedArcaneCrystal
    {
        get => ExtraFlags1[2];
        set => ExtraFlags1 = ExtraFlags1.With(2, value);
    }

    public bool UsedGalaxyPearl
    {
        get => ExtraFlags1[3];
        set => ExtraFlags1 = ExtraFlags1.With(3, value);
    }

    public bool UsedGummyWorm
    {
        get => ExtraFlags1[4];
        set => ExtraFlags1 = ExtraFlags1.With(4, value);
    }

    public bool UsedAmbrosia
    {
        get => ExtraFlags1[5];
        set => ExtraFlags1 = ExtraFlags1.With(5, value);
    }

    public bool AteArtisanBread
    {
        get => ExtraFlags1[6];
        set => ExtraFlags1 = ExtraFlags1.With(6, value);
    }
}
