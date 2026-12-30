using Spectre.Packets.Connection;
using Spectre.Packets.Modules;
using Spectre.Packets.Npc;
using Spectre.Packets.Player;
using Spectre.Packets.Projectile;
using Spectre.Packets.Types;
using Spectre.Packets.World;

namespace Spectre.Packets.Tests;

/// <summary>Packets filled the way the game would fill them.</summary>
internal static class SamplePackets
{
    public static IEnumerable<PacketBase> All() =>
    [
        PlayerUpdate(),
        MinimalPlayerUpdate(),
        NpcUpdate(),
        MinimalNpcUpdate(),
        ProjectileUpdate(),
        MinimalProjectileUpdate(),
        WorldInfo(),
        Tile(),
        new PlaceItemFrame { TileX = 120, TileY = 240, ItemType = 321, Prefix = 5, Stack = 2 },
        new Ping(),
        new ClientSyncedInventory(),
        new PlayerBuffs { PlayerSlot = 7, BuffTypes = { [0] = 22, [1] = 1, [2] = 999 } },
        new CreateCombatTextExtended { X = 12.5f, Y = -3.25f, Color = new Color3(10, 20, 30), Text = "Hello 123" },
        ItemDrop(),
        UpdateItemDrop(),
        SyncItemsWithShimmer(),
        SyncItemCannotBeTakenByEnemies(),
        TweakItem(),
        QuickStackRequest(),
        QuickStackBlockedChests(),
        PlayerHurtV2(),
        PlayerDeathV2(),
        SyncRevengeMarker(),
        EmoteBubble(),
        EmoteBubbleRemoval(),
        DisplayDollUpdate(),
        DisplayDollItem(),
        DisplayDollPose(),
        HatRackItem(),
        TileEntityRemoval(),
        TileSendSquare(),
        SyncProjectileTrackers(),
        TileSendSection(),
        new LoadNetModulePacket { ModuleId = 999, RawPayload = [1, 3, 3, 7, 9] },
        .. Modules().Select(module => new LoadNetModulePacket { Module = module })
    ];

    public static IEnumerable<NetModulePayloadBase> Modules()
    {
        yield return new NetLiquidModulePayload
        {
            Changes =
            {
                new NetLiquidChangeData { PackedTileCoordinates = (100 << 16) | 200, LiquidAmount = 120, LiquidType = 3 },
                new NetLiquidChangeData { PackedTileCoordinates = (101 << 16) | 201, LiquidAmount = 45, LiquidType = 1 }
            }
        };
        yield return NetTextModulePayload.CreateClientMessage("/home 1", "Say");
        yield return NetTextModulePayload.CreateServerMessage(
            NetworkText.FromLiteral("Hello from the server"), new Color3(10, 20, 30), authorId: 255);
        yield return new NetPingModulePayload { PositionX = 420.5f, PositionY = -12.25f };
        yield return new NetAmbienceModulePayload { PlayerId = 14, Seed = 123456789, SkyEntityType = 6 };
        yield return new NetBestiaryModulePayload { UnlockType = BestiaryUnlockType.Kill, NpcNetId = 222, KillCount = 37 };
        yield return new NetBestiaryModulePayload { UnlockType = BestiaryUnlockType.Sight, NpcNetId = 98 };
        yield return new NetCreativeUnlocksModulePayload { ItemId = 4000, SacrificeCount = 100 };
        yield return new NetCreativeUnlocksPlayerReportModulePayload { UserId = 5, ItemId = 4000, Amount = 25 };
        yield return new NetCreativePowersModulePayload
        {
            PowerId = (ushort)CreativePowerId.Godmode,
            PerPlayerToggleMessageType = PerPlayerTogglePowerMessageType.SyncEveryone,
            PlayerStates = { [1] = true, [7] = true, [42] = true }
        };
        yield return new NetTeleportPylonModulePayload
        {
            SubType = TeleportPylonSubPacketType.PlayerRequestsTeleport,
            TileX = 320,
            TileY = 480,
            PylonType = 4
        };
        yield return new NetParticlesModulePayload
        {
            ParticleType = 8,
            PositionX = 80.5f,
            PositionY = 160.25f,
            MovementX = -1.75f,
            MovementY = 3.5f,
            UniqueInfoPiece = 9123,
            InvokingPlayerIndex = 4
        };
        yield return new NetCreativePowerPermissionsModulePayload
        {
            Action = CreativePowerPermissionsAction.SetPermissionLevel,
            PowerId = 18,
            PermissionLevel = 2
        };
        yield return new NetBannersModulePayload
        {
            MessageType = BannerModuleMessageType.FullState,
            KillCounts = [5, 10, 15, 20],
            ClaimableBannerCounts = [1, 0, 3]
        };
        yield return new NetBannersModulePayload
        {
            MessageType = BannerModuleMessageType.ClaimResponse,
            BannerId = 123,
            ClaimableAmount = 2,
            Granted = true
        };
        yield return CraftingRequest();
        yield return CraftingResponse();
        yield return new NetLeashedEntityModulePayload
        {
            MessageType = LeashedEntityMessageType.FullSync,
            Slot = 17,
            EntityType = (int)LeashedEntityNetworkType.ShimmerFlyCritter,
            AnchorX = 12,
            AnchorY = 34,
            NpcType = 654,
            SizeX = 18f,
            SizeY = 22f,
            RelativePositionX = 12.5f,
            RelativePositionY = -7.25f,
            DirectionIsPositive = true,
            RandomState = 0x12345678,
            WaitTime = 45,
            CritterState = 3,
            TargetOffsetX = -4,
            TargetOffsetY = 7,
            ShimmerFlyOldPositionsLength = 6
        };
        yield return new NetUnbreakableWallScanModulePayload { PlayerSlot = 21, InsideUnbreakableWalls = true };
    }

    private static NetCraftingRequestsModulePayload CraftingRequest()
    {
        var module = new NetCraftingRequestsModulePayload();
        module.SetRequest();
        module.RequestedItems.Add(new CraftingRequestItemData { ItemIdOrRecipeGroup = 500, Stack = 12 });
        module.RequestedItems.Add(new CraftingRequestItemData { ItemIdOrRecipeGroup = -14, Stack = 3 });
        module.ChestIndices.Add(7);
        module.ChestIndices.Add(18);
        return module;
    }

    private static NetCraftingRequestsModulePayload CraftingResponse()
    {
        var module = new NetCraftingRequestsModulePayload();
        module.SetResponse(approved: true);
        return module;
    }

    public static PlayerUpdate MinimalPlayerUpdate() => new()
    {
        PlayerSlot = 3,
        SelectedItem = 1,
        PositionX = 5f,
        PositionY = 6f
    };

    public static NpcUpdate MinimalNpcUpdate() => new()
    {
        NpcIndex = 5,
        PositionX = 96f,
        PositionY = 48f,
        FullLife = true,
        NpcNetId = 46
    };

    public static ProjectileUpdate ProjectileUpdate() => new()
    {
        Key = new ProjectileKey(spawner: 3, index: 42, generation: 7),
        PositionX = 100f,
        PositionY = 200f,
        VelocityX = -4f,
        VelocityY = 9.5f,
        Type = 640,
        HasFlags2 = true,
        HasAi0 = true,
        Ai0 = 1.25f,
        HasAi1 = true,
        Ai1 = -2.5f,
        HasAi2 = true,
        Ai2 = 3.75f,
        HasBannerId = true,
        BannerId = 289,
        HasDamage = true,
        Damage = 77,
        HasKnockback = true,
        Knockback = 6.5f,
        HasOriginalDamage = true,
        OriginalDamage = 70
    };

    public static ProjectileUpdate MinimalProjectileUpdate() => new()
    {
        Key = new ProjectileKey(spawner: 1, index: 2, generation: 3),
        PositionX = 10f,
        PositionY = 20f,
        Type = 1
    };

    public static PlayerUpdate PlayerUpdate() => new()
    {
        PlayerSlot = 7,
        ControlUp = true,
        ControlRight = true,
        ControlUseItem = true,
        Direction = 1,
        Pulley = true,
        PulleyDir = 2,
        HasVelocity = true,
        VortexStealthActive = true,
        GravDir = -1,
        ShieldRaised = true,
        MountActive = true,
        TryKeepingHoveringUp = true,
        IsVoidVaultEnabled = true,
        HasPotionOfReturn = true,
        TryKeepingHoveringDown = true,
        IsSleeping = true,
        AutoReuseAllWeapons = true,
        ControlUseTile = true,
        HasCameraTarget = true,
        LastItemUseAttemptSuccess = true,
        SelectedItem = 11,
        PositionX = 120.5f,
        PositionY = -55.25f,
        VelocityX = 1.75f,
        VelocityY = -0.5f,
        MountType = 345,
        PotionReturnOrigX = 10f,
        PotionReturnOrigY = 20f,
        PotionReturnHomeX = 30f,
        PotionReturnHomeY = 40f,
        CameraTargetX = -12.5f,
        CameraTargetY = 88.125f
    };

    public static NpcUpdate NpcUpdate() => new()
    {
        NpcIndex = 42,
        PositionX = 100.5f,
        PositionY = -80.25f,
        VelocityX = 1.5f,
        VelocityY = -2.75f,
        Target = 7,
        Direction = -1,
        DirectionY = 1,
        SpriteDirection = -1,
        FullLife = false,
        HasAi = new[] { true, false, true, true },
        Ai = new[] { 1.25f, 0f, -3.5f, 9f },
        HasPlayerCount = true,
        PlayerCount = 2,
        SpawnedFromStatue = true,
        HasStrengthMultiplier = true,
        StrengthMultiplier = 1.35f,
        ForceReset = true,
        ShimmerTransparent = true,
        NpcNetId = 1234,
        Life = 2048,
        HasReleaseOwner = true,
        ReleaseOwner = 12
    };

    public static WorldInfo WorldInfo() => new()
    {
        Time = 123456,
        DayTime = true,
        BloodMoon = true,
        Eclipse = false,
        MoonPhase = 3,
        MaxTilesX = 8400,
        MaxTilesY = 2400,
        SpawnTileX = 420,
        SpawnTileY = 300,
        WorldSurface = 250,
        RockLayer = 800,
        WorldId = 99887766,
        WorldName = "Test World",
        GameMode = 2,
        WorldUniqueId = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16 },
        WorldGeneratorVersion = 0x1122334455667788UL,
        MoonType = 4,
        TreeBg = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13 },
        IceBackStyle = 6,
        JungleBackStyle = 7,
        HellBackStyle = 8,
        WindSpeedTarget = 0.45f,
        NumClouds = 22,
        TreeX = new[] { 100, 200, 300 },
        TreeStyle = new byte[] { 3, 4, 5, 6 },
        CaveBackX = new[] { 400, 500, 600 },
        CaveBackStyle = new byte[] { 7, 8, 9, 10 },
        TreeTopData = new byte[] { 5, 4, 3, 2, 1, 0, 9, 8, 7, 6, 5, 4, 3 },
        MaxRaining = 0.9f,
        EventFlags1 = 0b_0101_1010,
        EventFlags2 = 0b_0011_0101,
        EventFlags3 = 0b_1100_0011,
        EventFlags4 = 0b_1010_1010,
        EventFlags5 = 0b_0101_0101,
        EventFlags6 = 0b_1111_0000,
        EventFlags7 = 0b_0000_1111,
        EventFlags8 = 0b_1001_0110,
        EventFlags9 = 0b_0110_1001,
        EventFlags10 = 0b_0011_1100,
        SkyblockFlags = 0b_1010_0001,
        SundialCooldown = 2,
        MoondialCooldown = 3,
        OreTierCopper = 12,
        OreTierIron = 34,
        OreTierSilver = 56,
        OreTierGold = 78,
        OreTierCobalt = 90,
        OreTierMythril = 91,
        OreTierAdamantite = 92,
        InvasionType = -4,
        LobbyId = 0x8877665544332211UL,
        SandstormSeverity = 0.65f,
        ExtraSpawnPoints =
        [
            new ExtraSpawnPointData { TileX = 10, TileY = 20 },
            new ExtraSpawnPointData { TileX = 30, TileY = 40 }
        ]
    };

    public static Tile Tile() => new()
    {
        Action = TileManipulationAction.ReplaceTile,
        TileX = 123,
        TileY = 456,
        TileType = 597,
        Style = 9
    };

    public static ItemDrop ItemDrop() => new()
    {
        ItemIndex = 17,
        PositionX = 100.25f,
        PositionY = -22.5f,
        VelocityX = 1.5f,
        VelocityY = -0.75f,
        Stack = 27,
        Prefix = 3,
        Flags = new BitsByte(0b_0000_0011),
        ItemType = 505
    };

    public static UpdateItemDrop UpdateItemDrop() => new()
    {
        ItemIndex = 18,
        PositionX = -10f,
        PositionY = 44.5f,
        VelocityX = 0.125f,
        VelocityY = 3.75f,
        Stack = 2,
        Prefix = 1,
        Flags = new BitsByte(0b_0000_0010),
        ItemType = 777
    };

    public static SyncItemsWithShimmer SyncItemsWithShimmer() => new()
    {
        ItemIndex = 19,
        PositionX = 14f,
        PositionY = 28f,
        VelocityX = -3f,
        VelocityY = 9f,
        Stack = 99,
        Prefix = 6,
        Flags = new BitsByte(0b_0000_0001),
        ItemType = 1200,
        Shimmered = true,
        ShimmerTime = 42.75f
    };

    public static SyncItemCannotBeTakenByEnemies SyncItemCannotBeTakenByEnemies() => new()
    {
        ItemIndex = 20,
        PositionX = -100f,
        PositionY = 250f,
        VelocityX = 6.5f,
        VelocityY = -4.25f,
        Stack = 5,
        Prefix = 11,
        Flags = new BitsByte(0b_0000_0010),
        ItemType = 87,
        EnemyTakeDelay = 120
    };

    public static TweakItem TweakItem() => new()
    {
        ItemIndex = 222,
        HasColor = true,
        PackedColor = 0xFFAABBCC,
        HasDamage = true,
        Damage = 345,
        HasKnockBack = true,
        KnockBack = 7.25f,
        HasUseAnimation = true,
        UseAnimation = 19,
        HasUseTime = true,
        UseTime = 14,
        HasShoot = true,
        Shoot = 906,
        HasShootSpeed = true,
        ShootSpeed = 13.5f,
        HasWidth = true,
        Width = 28,
        HasHeight = true,
        Height = 32,
        HasScale = true,
        Scale = 1.2f,
        HasAmmo = true,
        Ammo = 97,
        HasUseAmmo = true,
        UseAmmo = 98,
        HasNotAmmo = true,
        NotAmmo = true
    };

    public static ForceItemIntoNearestChest QuickStackRequest() => new()
    {
        PayloadKind = QuickStackPayloadKind.ClientRequest,
        SlotIds = new short[] { 5, 12, 44, 301 },
        SmartStack = true
    };

    public static ForceItemIntoNearestChest QuickStackBlockedChests() => new()
    {
        PayloadKind = QuickStackPayloadKind.BlockedChests,
        BlockedChestIds = new ushort[] { 1, 7, 99, 511 }
    };

    public static PlayerHurtV2 PlayerHurtV2()
    {
        var packet = new PlayerHurtV2
        {
            PlayerSlot = 8,
            Damage = 144,
            HitDirection = -1,
            IsCritical = true,
            IsPvp = false,
            HitContext = -7
        };
        packet.Reason.SourcePlayerIndex = 3;
        packet.Reason.SourceProjectileLocalIndex = 77;
        packet.Reason.SourceProjectileType = 931;
        packet.Reason.SourceItemType = 2500;
        packet.Reason.SourceItemPrefix = 12;
        return packet;
    }

    public static PlayerDeathV2 PlayerDeathV2()
    {
        var packet = new PlayerDeathV2
        {
            PlayerSlot = 5,
            Damage = 250,
            HitDirection = 1,
            IsPvp = true
        };
        packet.Reason.SourceNpcIndex = 120;
        packet.Reason.SourceOtherIndex = 9;
        packet.Reason.SourceCustomReason = "was tested";
        return packet;
    }

    public static SyncRevengeMarker SyncRevengeMarker()
    {
        var packet = new SyncRevengeMarker();
        packet.Marker.UniqueId = 9981;
        packet.Marker.LocationX = 440.5f;
        packet.Marker.LocationY = -122.25f;
        packet.Marker.NpcNetId = 77;
        packet.Marker.NpcHpPercent = 0.33f;
        packet.Marker.NpcTypeAgainstDiscouragement = 23;
        packet.Marker.NpcAiStyleAgainstDiscouragement = 14;
        packet.Marker.CoinsValue = 123456;
        packet.Marker.BaseValue = 789.25f;
        packet.Marker.SpawnedFromStatue = true;
        return packet;
    }

    public static EmoteBubble EmoteBubble() => new()
    {
        BubbleId = 4321,
        AnchorType = EmoteBubbleAnchorType.Player,
        AnchorMeta = 17,
        LifeTime = 360,
        EmoteId = 150,
        HasMetadata = true,
        Metadata = 45
    };

    public static EmoteBubble EmoteBubbleRemoval() => new()
    {
        BubbleId = 4322,
        IsRemoval = true
    };

    public static UpdateTileEntity DisplayDollUpdate()
    {
        var entity = new DisplayDollTileEntityData
        {
            TileX = 420,
            TileY = 240,
            Pose = 3
        };

        entity.Equipment[0].ItemType = 100;
        entity.Equipment[0].Prefix = 1;
        entity.Equipment[0].Stack = 1;
        entity.Equipment[4].ItemType = 200;
        entity.Equipment[4].Prefix = 2;
        entity.Equipment[4].Stack = 1;
        entity.Equipment[8].ItemType = 300;
        entity.Equipment[8].Prefix = 3;
        entity.Equipment[8].Stack = 1;

        entity.Dyes[1].ItemType = 400;
        entity.Dyes[1].Prefix = 4;
        entity.Dyes[1].Stack = 1;
        entity.Dyes[8].ItemType = 500;
        entity.Dyes[8].Prefix = 5;
        entity.Dyes[8].Stack = 1;

        entity.Misc[0].ItemType = 600;
        entity.Misc[0].Prefix = 6;
        entity.Misc[0].Stack = 1;

        return new UpdateTileEntity
        {
            TileEntityId = 71,
            Exists = true,
            Entity = entity
        };
    }

    public static TileEntityDisplayDollItemSync DisplayDollItem()
    {
        var packet = new TileEntityDisplayDollItemSync
        {
            PlayerSlot = 9,
            TileEntityId = 321,
            ItemIndex = 4,
            Command = DisplayDollItemSyncCommand.Equipment
        };
        packet.Item.ItemType = 1777;
        packet.Item.Prefix = 8;
        packet.Item.Stack = 1;
        return packet;
    }

    public static TileEntityDisplayDollItemSync DisplayDollPose() => new()
    {
        PlayerSlot = 10,
        TileEntityId = 322,
        ItemIndex = 3,
        Command = DisplayDollItemSyncCommand.Pose,
        Pose = 3
    };

    public static TileEntityHatRackItemSync HatRackItem()
    {
        var packet = new TileEntityHatRackItemSync
        {
            PlayerSlot = 11,
            TileEntityId = 654,
            ItemIndex = 1,
            IsDyeSlot = true
        };
        packet.Item.ItemType = 2450;
        packet.Item.Prefix = 4;
        packet.Item.Stack = 1;
        return packet;
    }

    public static UpdateTileEntity TileEntityRemoval() => new()
    {
        TileEntityId = 72,
        Exists = false
    };

    public static TileSendSquare TileSendSquare() => new()
    {
        TileX = 150,
        TileY = 220,
        Width = 2,
        Height = 1,
        ChangeType = TileChangeType.ShimmerWater,
        Tiles =
        [
            new TileSquareCellData
            {
                IsActive = true,
                TileType = 395,
                FrameX = 36,
                FrameY = 54,
                WallType = 12,
                LiquidAmount = 80,
                LiquidType = 2,
                Wire = true,
                Wire2 = true,
                Wire4 = true,
                Actuator = true,
                TileColor = 7,
                WallColor = 5,
                Slope = 3,
                FullbrightBlock = true,
                InvisibleWall = true
            },
            new TileSquareCellData
            {
                IsActive = true,
                TileType = 1,
                WallType = 0,
                LiquidAmount = 0,
                HalfBrick = true,
                InActive = true,
                Wire3 = true,
                Slope = 0
            }
        ]
    };

    public static SyncProjectileTrackers SyncProjectileTrackers()
    {
        var packet = new SyncProjectileTrackers
        {
            PlayerSlot = 12
        };
        packet.PiggyBankProjectile.Key = new ProjectileKey(spawner: 12, index: 123, generation: 45);
        packet.PiggyBankProjectile.ProjectileType = 525;
        return packet;
    }

    public static TileSendSection TileSendSection() => new()
    {
        StartX = 200,
        StartY = 300,
        Width = 3,
        Height = 2,
        Tiles =
        [
            new TileSectionCellData
            {
                IsActive = true,
                TileType = 21,
                FrameX = 0,
                FrameY = 0,
                WallType = 1
            },
            new TileSectionCellData
            {
                IsActive = true,
                TileType = 85,
                FrameX = 0,
                FrameY = 0
            },
            new TileSectionCellData
            {
                IsActive = true,
                TileType = 378,
                FrameX = 0,
                FrameY = 0
            },
            new TileSectionCellData
            {
                IsActive = false,
                WallType = 300,
                WallColor = 9,
                InvisibleWall = true
            },
            new TileSectionCellData
            {
                IsActive = false,
                WallType = 300,
                WallColor = 9,
                InvisibleWall = true
            },
            new TileSectionCellData
            {
                IsActive = true,
                TileType = 1,
                LiquidAmount = 64,
                LiquidType = TileSectionLiquidType.Shimmer,
                Wire = true,
                FullbrightBlock = true
            }
        ],
        Chests =
        [
            new TileSectionChestData
            {
                ChestId = 10,
                TileX = 200,
                TileY = 300,
                Name = "SectionChest"
            }
        ],
        Signs =
        [
            new TileSectionSignData
            {
                SignId = 11,
                TileX = 201,
                TileY = 300,
                Text = "SectionSign"
            }
        ],
        TileEntities =
        [
            new TileSectionTileEntityEntry
            {
                EntityId = 12,
                Data = new TrainingDummyTileEntitySectionData
                {
                    TileX = 202,
                    TileY = 300,
                    NpcIndex = 44
                }
            }
        ]
    };
}
