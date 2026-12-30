using Spectre.Packets.Types;

namespace Spectre.Packets.World;

/// <summary>Changes stats of an item in the world, only the fields whose flag is set.</summary>
[Packet((byte)PacketTypes.TweakItem, PacketDirection.ServerToClient)]
public sealed class TweakItem : PacketBase
{
    public override byte Id => (byte)PacketTypes.TweakItem;

    public short ItemIndex { get; set; }

    public bool HasColor { get; set; }
    public uint PackedColor { get; set; }

    public bool HasDamage { get; set; }
    public ushort Damage { get; set; }

    public bool HasKnockBack { get; set; }
    public float KnockBack { get; set; }

    public bool HasUseAnimation { get; set; }
    public ushort UseAnimation { get; set; }

    public bool HasUseTime { get; set; }
    public ushort UseTime { get; set; }

    public bool HasShoot { get; set; }
    public short Shoot { get; set; }

    public bool HasShootSpeed { get; set; }
    public float ShootSpeed { get; set; }

    /// <summary>
    /// Width and height exist until protocol 326. A protocol 329 client misreads a packet that has them.
    /// </summary>
    public bool HasWidth { get; set; }
    public ushort Width { get; set; }

    public bool HasHeight { get; set; }
    public ushort Height { get; set; }

    public bool HasScale { get; set; }
    public float Scale { get; set; }

    public bool HasAmmo { get; set; }
    public short Ammo { get; set; }

    public bool HasUseAmmo { get; set; }
    public short UseAmmo { get; set; }

    public bool HasNotAmmo { get; set; }
    public bool NotAmmo { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt16(ItemIndex);
        BitsByte primaryFlags = BuildPrimaryFlags();
        primaryFlags.Write(ref writer);

        if (HasColor)
            writer.WriteUInt32(PackedColor);

        if (HasDamage)
            writer.WriteUInt16(Damage);

        if (HasKnockBack)
            writer.WriteSingle(KnockBack);

        if (HasUseAnimation)
            writer.WriteUInt16(UseAnimation);

        if (HasUseTime)
            writer.WriteUInt16(UseTime);

        if (HasShoot)
            writer.WriteInt16(Shoot);

        if (HasShootSpeed)
            writer.WriteSingle(ShootSpeed);

        if (!primaryFlags[7])
            return;

        BuildSecondaryFlags().Write(ref writer);

        if (HasWidth)
            writer.WriteUInt16(Width);

        if (HasHeight)
            writer.WriteUInt16(Height);

        if (HasScale)
            writer.WriteSingle(Scale);

        if (HasAmmo)
            writer.WriteInt16(Ammo);

        if (HasUseAmmo)
            writer.WriteInt16(UseAmmo);

        if (HasNotAmmo)
            writer.WriteBoolean(NotAmmo);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        ItemIndex = reader.ReadInt16();
        BitsByte primaryFlags = BitsByte.Read(ref reader);

        HasColor = primaryFlags[0];
        PackedColor = HasColor ? reader.ReadUInt32() : 0;

        HasDamage = primaryFlags[1];
        Damage = HasDamage ? reader.ReadUInt16() : (ushort)0;

        HasKnockBack = primaryFlags[2];
        KnockBack = HasKnockBack ? reader.ReadSingle() : 0f;

        HasUseAnimation = primaryFlags[3];
        UseAnimation = HasUseAnimation ? reader.ReadUInt16() : (ushort)0;

        HasUseTime = primaryFlags[4];
        UseTime = HasUseTime ? reader.ReadUInt16() : (ushort)0;

        HasShoot = primaryFlags[5];
        Shoot = HasShoot ? reader.ReadInt16() : (short)0;

        HasShootSpeed = primaryFlags[6];
        ShootSpeed = HasShootSpeed ? reader.ReadSingle() : 0f;

        BitsByte secondaryFlags = primaryFlags[7] ? BitsByte.Read(ref reader) : default;

        HasWidth = secondaryFlags[0];
        Width = HasWidth ? reader.ReadUInt16() : (ushort)0;

        HasHeight = secondaryFlags[1];
        Height = HasHeight ? reader.ReadUInt16() : (ushort)0;

        HasScale = secondaryFlags[2];
        Scale = HasScale ? reader.ReadSingle() : 0f;

        HasAmmo = secondaryFlags[3];
        Ammo = HasAmmo ? reader.ReadInt16() : (short)0;

        HasUseAmmo = secondaryFlags[4];
        UseAmmo = HasUseAmmo ? reader.ReadInt16() : (short)0;

        HasNotAmmo = secondaryFlags[5];
        NotAmmo = HasNotAmmo && reader.ReadBoolean();
    }

    public override void Reset()
    {
        ItemIndex = 0;
        HasColor = false;
        PackedColor = 0;
        HasDamage = false;
        Damage = 0;
        HasKnockBack = false;
        KnockBack = 0f;
        HasUseAnimation = false;
        UseAnimation = 0;
        HasUseTime = false;
        UseTime = 0;
        HasShoot = false;
        Shoot = 0;
        HasShootSpeed = false;
        ShootSpeed = 0f;
        HasWidth = false;
        Width = 0;
        HasHeight = false;
        Height = 0;
        HasScale = false;
        Scale = 0f;
        HasAmmo = false;
        Ammo = 0;
        HasUseAmmo = false;
        UseAmmo = 0;
        HasNotAmmo = false;
        NotAmmo = false;
    }

    /// <summary>Removes width and height for protocol 329. True if either was set.</summary>
    public bool StripSizeFields()
    {
        bool changed = HasWidth || HasHeight;
        HasWidth = false;
        Width = 0;
        HasHeight = false;
        Height = 0;
        return changed;
    }

    private BitsByte BuildPrimaryFlags()
    {
        BitsByte flags = 0;
        flags[0] = HasColor;
        flags[1] = HasDamage;
        flags[2] = HasKnockBack;
        flags[3] = HasUseAnimation;
        flags[4] = HasUseTime;
        flags[5] = HasShoot;
        flags[6] = HasShootSpeed;
        flags[7] = HasWidth || HasHeight || HasScale || HasAmmo || HasUseAmmo || HasNotAmmo;
        return flags;
    }

    private BitsByte BuildSecondaryFlags()
    {
        BitsByte flags = 0;
        flags[0] = HasWidth;
        flags[1] = HasHeight;
        flags[2] = HasScale;
        flags[3] = HasAmmo;
        flags[4] = HasUseAmmo;
        flags[5] = HasNotAmmo;
        return flags;
    }
}
