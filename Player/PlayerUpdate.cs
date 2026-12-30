using Spectre.Packets.Types;

namespace Spectre.Packets.Player;

/// <summary>Controls, position and movement state of a player. The server passes it on.</summary>
[Packet((byte)PacketTypes.PlayerUpdate, PacketDirection.Both)]
public sealed class PlayerUpdate : PacketBase
{
    public override byte Id => (byte)PacketTypes.PlayerUpdate;

    public byte PlayerSlot { get; set; }

    public bool ControlUp { get; set; }
    public bool ControlDown { get; set; }
    public bool ControlLeft { get; set; }
    public bool ControlRight { get; set; }
    public bool ControlJump { get; set; }
    public bool ControlUseItem { get; set; }

    /// <summary>1 right, -1 left.</summary>
    public int Direction { get; set; } = 1;

    /// <summary>Since protocol 325.</summary>
    public bool ControlDash { get; set; }

    public bool Pulley { get; set; }

    /// <summary>1 or 2, only kept when <see cref="Pulley"/> is set.</summary>
    public byte PulleyDir { get; set; }

    /// <summary>The velocity is only sent with this.</summary>
    public bool HasVelocity { get; set; }
    public bool VortexStealthActive { get; set; }

    /// <summary>1 normal, -1 flipped.</summary>
    public int GravDir { get; set; } = 1;
    public bool ShieldRaised { get; set; }
    public bool Ghost { get; set; }

    /// <summary>The mount type is only sent with this.</summary>
    public bool MountActive { get; set; }

    public bool TryKeepingHoveringUp { get; set; }
    public bool IsVoidVaultEnabled { get; set; }
    public bool IsSitting { get; set; }
    public bool DownedDD2 { get; set; }
    public bool IsPetting { get; set; }
    public bool IsPetSmall { get; set; }

    /// <summary>The two Potion of Return positions are only sent with this.</summary>
    public bool HasPotionOfReturn { get; set; }
    public bool TryKeepingHoveringDown { get; set; }

    public bool IsSleeping { get; set; }
    public bool AutoReuseAllWeapons { get; set; }
    public bool ControlDownHold { get; set; }
    public bool IsOperatingAnotherEntity { get; set; }
    public bool ControlUseTile { get; set; }

    /// <summary>The camera target is only sent with this.</summary>
    public bool HasCameraTarget { get; set; }
    public bool LastItemUseAttemptSuccess { get; set; }

    /// <summary>Since protocol 325.</summary>
    public bool AccSnappingStoneLightUp { get; set; }

    /// <summary>Selected inventory slot.</summary>
    public byte SelectedItem { get; set; }

    /// <summary>In pixels, as are all positions below.</summary>
    public float PositionX { get; set; }
    public float PositionY { get; set; }
    public float VelocityX { get; set; }
    public float VelocityY { get; set; }

    public ushort MountType { get; set; }

    /// <summary>Where the potion was used.</summary>
    public float PotionReturnOrigX { get; set; }
    public float PotionReturnOrigY { get; set; }

    /// <summary>Where it took the player.</summary>
    public float PotionReturnHomeX { get; set; }
    public float PotionReturnHomeY { get; set; }

    public float CameraTargetX { get; set; }
    public float CameraTargetY { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);

        BitsByte ctrl = 0;
        ctrl[0] = ControlUp;
        ctrl[1] = ControlDown;
        ctrl[2] = ControlLeft;
        ctrl[3] = ControlRight;
        ctrl[4] = ControlJump;
        ctrl[5] = ControlUseItem;
        ctrl[6] = Direction == 1;
        ctrl[7] = ControlDash;
        ctrl.Write(ref writer);

        BitsByte status = 0;
        status[0] = Pulley;
        status[1] = Pulley && PulleyDir == 2;
        status[2] = HasVelocity;
        status[3] = VortexStealthActive;
        status[4] = GravDir == 1;
        status[5] = ShieldRaised;
        status[6] = Ghost;
        status[7] = MountActive;
        status.Write(ref writer);

        BitsByte misc = 0;
        misc[0] = TryKeepingHoveringUp;
        misc[1] = IsVoidVaultEnabled;
        misc[2] = IsSitting;
        misc[3] = DownedDD2;
        misc[4] = IsPetting;
        misc[5] = IsPetSmall;
        misc[6] = HasPotionOfReturn;
        misc[7] = TryKeepingHoveringDown;
        misc.Write(ref writer);

        BitsByte extra = 0;
        extra[0] = IsSleeping;
        extra[1] = AutoReuseAllWeapons;
        extra[2] = ControlDownHold;
        extra[3] = IsOperatingAnotherEntity;
        extra[4] = ControlUseTile;
        extra[5] = HasCameraTarget;
        extra[6] = LastItemUseAttemptSuccess;
        extra[7] = AccSnappingStoneLightUp;
        extra.Write(ref writer);

        writer.WriteByte(SelectedItem);
        writer.WriteSingle(PositionX);
        writer.WriteSingle(PositionY);

        if (HasVelocity)
        {
            writer.WriteSingle(VelocityX);
            writer.WriteSingle(VelocityY);
        }

        if (MountActive)
            writer.WriteUInt16(MountType);

        if (HasPotionOfReturn)
        {
            writer.WriteSingle(PotionReturnOrigX);
            writer.WriteSingle(PotionReturnOrigY);
            writer.WriteSingle(PotionReturnHomeX);
            writer.WriteSingle(PotionReturnHomeY);
        }

        if (HasCameraTarget)
        {
            writer.WriteSingle(CameraTargetX);
            writer.WriteSingle(CameraTargetY);
        }
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();

        BitsByte ctrl = BitsByte.Read(ref reader);
        ControlUp = ctrl[0];
        ControlDown = ctrl[1];
        ControlLeft = ctrl[2];
        ControlRight = ctrl[3];
        ControlJump = ctrl[4];
        ControlUseItem = ctrl[5];
        Direction = ctrl[6] ? 1 : -1;
        ControlDash = ctrl[7];

        BitsByte status = BitsByte.Read(ref reader);
        Pulley = status[0];
        PulleyDir = (byte)(status[1] ? 2 : 1);
        HasVelocity = status[2];
        VortexStealthActive = status[3];
        GravDir = status[4] ? 1 : -1;
        ShieldRaised = status[5];
        Ghost = status[6];
        MountActive = status[7];

        BitsByte misc = BitsByte.Read(ref reader);
        TryKeepingHoveringUp = misc[0];
        IsVoidVaultEnabled = misc[1];
        IsSitting = misc[2];
        DownedDD2 = misc[3];
        IsPetting = misc[4];
        IsPetSmall = misc[5];
        HasPotionOfReturn = misc[6];
        TryKeepingHoveringDown = misc[7];

        BitsByte extra = BitsByte.Read(ref reader);
        IsSleeping = extra[0];
        AutoReuseAllWeapons = extra[1];
        ControlDownHold = extra[2];
        IsOperatingAnotherEntity = extra[3];
        ControlUseTile = extra[4];
        HasCameraTarget = extra[5];
        LastItemUseAttemptSuccess = extra[6];
        AccSnappingStoneLightUp = extra[7];

        SelectedItem = reader.ReadByte();
        PositionX = reader.ReadSingle();
        PositionY = reader.ReadSingle();

        VelocityX = HasVelocity ? reader.ReadSingle() : 0f;
        VelocityY = HasVelocity ? reader.ReadSingle() : 0f;

        MountType = MountActive ? reader.ReadUInt16() : (ushort)0;

        PotionReturnOrigX = HasPotionOfReturn ? reader.ReadSingle() : 0f;
        PotionReturnOrigY = HasPotionOfReturn ? reader.ReadSingle() : 0f;
        PotionReturnHomeX = HasPotionOfReturn ? reader.ReadSingle() : 0f;
        PotionReturnHomeY = HasPotionOfReturn ? reader.ReadSingle() : 0f;

        CameraTargetX = HasCameraTarget ? reader.ReadSingle() : 0f;
        CameraTargetY = HasCameraTarget ? reader.ReadSingle() : 0f;
    }

    public override void Reset()
    {
        PlayerSlot = 0;

        ControlUp = false;
        ControlDown = false;
        ControlLeft = false;
        ControlRight = false;
        ControlJump = false;
        ControlUseItem = false;
        Direction = 1;
        ControlDash = false;

        Pulley = false;
        PulleyDir = 0;
        HasVelocity = false;
        VortexStealthActive = false;
        GravDir = 1;
        ShieldRaised = false;
        Ghost = false;
        MountActive = false;

        TryKeepingHoveringUp = false;
        IsVoidVaultEnabled = false;
        IsSitting = false;
        DownedDD2 = false;
        IsPetting = false;
        IsPetSmall = false;
        HasPotionOfReturn = false;
        TryKeepingHoveringDown = false;

        IsSleeping = false;
        AutoReuseAllWeapons = false;
        ControlDownHold = false;
        IsOperatingAnotherEntity = false;
        ControlUseTile = false;
        HasCameraTarget = false;
        LastItemUseAttemptSuccess = false;
        AccSnappingStoneLightUp = false;

        SelectedItem = 0;
        PositionX = 0f;
        PositionY = 0f;
        VelocityX = 0f;
        VelocityY = 0f;
        MountType = 0;

        PotionReturnOrigX = 0f;
        PotionReturnOrigY = 0f;
        PotionReturnHomeX = 0f;
        PotionReturnHomeY = 0f;

        CameraTargetX = 0f;
        CameraTargetY = 0f;
    }
}
