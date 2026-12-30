# Packets

Every message of protocol 329 (Terraria 1.4.6 to 1.4.6.2) with the class that reads and writes it,
and the few that only older versions or proxies use.
The layouts were compared with the network code of the PC game. Where an older protocol differs, the entry says so.
[protocol-changes.md](protocol-changes.md) lists the differences by version.

- A frame is a `ushort` length that counts itself, a `byte` id and the payload. The tables show the payload.
- Numbers are little endian, bits are counted from the lowest, 0.
- A `7-bit int` is what `BinaryWriter.Write7BitEncodedInt` writes. A `string` is its length in bytes as a `7-bit int`, then UTF-8.
- A `Color` is three bytes: red, green, blue.
- `TileX` and `TileY` count tiles. Other positions are in pixels unless the entry says otherwise, a tile is 16 pixels wide.
- Times are in ticks, 60 to a second.
- "Client to server" and "Server to client" say who sends a message in the unmodified game.
  "Both ways" also stands for messages the server passes on from one player to the others.

## Messages

### 1 ConnectRequest

Client to server. The first message of a client. The server answers with packet 3, or with 37 when it has a password, and kicks a client of another version.

| Type | Field | Notes |
| --- | --- | --- |
| `string` | `Version` | "Terraria" and the protocol number, "Terraria329" for 1.4.6 |

### 2 Disconnect

Server to client. Kicks the client, which shows the reason and disconnects.

| Type | Field | Notes |
| --- | --- | --- |
| `NetworkText` | `ReasonValue` | `Reason` is the same as a plain string |

### 3 ContinueConnecting

Server to client. Gives the client its player slot. The client then sends its character and packet 6.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | |
| `bool` | `ServerSpecialFlag` | bit 2 of the client's server flags, never read; the game sends false |

### 4 PlayerInfo

Both ways. Name and appearance of a player. The server takes it for the sender's own slot and passes it on.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | |
| `byte` | `SkinVariant` | |
| `byte` | `VoiceVariant` | 1 to 4 |
| `float` | `VoicePitchOffset` | -1 to 1 |
| `byte` | `Hair` | 228 and above become 0 |
| `string` | `Name` | at most 20 characters; a joining player is kicked for an empty, long or taken name |
| `byte` | `HairDye` | |
| `byte` | `HideVisuals1` | bit n hides the accessory in slot n |
| `byte` | `HideVisuals2` | bits 8 and up of the same mask |
| `byte` | `HideMisc` | bit 0 pet, bit 1 light pet |
| `Color` | `HairColor` | |
| `Color` | `SkinColor` | |
| `Color` | `EyeColor` | |
| `Color` | `ShirtColor` | |
| `Color` | `UnderShirtColor` | |
| `Color` | `PantsColor` | |
| `Color` | `ShoeColor` | |
| `byte` | `DifficultyFlags` | bit 0 mediumcore, bit 1 hardcore, bit 2 `ExtraAccessory`, bit 3 journey |
| `byte` | `TorchFlags` | bits 0-4: `UsingBiomeTorches`, `HappyFunTorchTime`, `UnlockedBiomeTorches`, `UnlockedSuperCart`, `EnabledSuperCart` |
| `byte` | `ExtraFlags1` | bits 0-3: `UsedAegisCrystal`, `UsedAegisFruit`, `UsedArcaneCrystal`, `UsedGalaxyPearl`; see below |

Bits 4 to 6 of `ExtraFlags1` are `UsedGummyWorm`, `UsedAmbrosia` and `AteArtisanBread`.

### 5 PlayerInventorySlot

Both ways. The content of one slot. The server stores it for the sender and passes on the slots other players may see.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | |
| `short` | `SlotIndex` | see below |
| `short` | `Stack` | |
| `byte` | `Prefix` | |
| `short` | `ItemNetId` | item type, 0 for empty |
| `byte` | flags | bit 0 `Favorited`, bit 1 `Blocked`: the owning client shows the slot as blocked |

| Number | Slots | Passed on |
| --- | --- | --- |
| 0 to 57 | inventory | yes |
| 58 | item on the mouse | yes |
| 59 to 78 | armor and accessories | yes |
| 79 to 88 | dyes | yes |
| 89 to 93 | miscellaneous equipment | yes |
| 94 to 98 | miscellaneous dyes | yes |
| 99 to 298 | piggy bank | no |
| 299 to 498 | safe | no |
| 499 | trash | no |
| 500 to 699 | Defender's Forge | no |
| 700 to 899 | Void Vault | yes |
| 900 to 919, 920 to 929 | loadout 1 armor, dyes | yes |
| 930 to 949, 950 to 959 | loadout 2 armor, dyes | yes |
| 960 to 979, 980 to 989 | loadout 3 armor, dyes | yes |

### 6 RequestWorldData

Client to server. Sent after the character. The server answers with packet 7. No payload.

### 7 WorldInfo

Server to client. The world's name, size, seeds, weather and progress. The client applies all of it.

| Type | Field | Notes |
| --- | --- | --- |
| `int` | `Time` | time since dawn or dusk |
| `byte` | flags | bit 0 `DayTime`, bit 1 `BloodMoon`, bit 2 `Eclipse` |
| `byte` | `MoonPhase` | |
| `short` | `MaxTilesX` | world width |
| `short` | `MaxTilesY` | world height |
| `short` | `SpawnTileX` | |
| `short` | `SpawnTileY` | |
| `short` | `WorldSurface` | |
| `short` | `RockLayer` | |
| `int` | `WorldId` | |
| `string` | `WorldName` | |
| `byte` | `GameMode` | |
| `bytes` | `WorldUniqueId` | 16 bytes, a guid |
| `ulong` | `WorldGeneratorVersion` | |
| `byte` | `MoonType` | |
| `byte` | `TreeBg` | 13 backgrounds: forest 1 to 4, corruption, jungle, snow, hallow, crimson, desert, ocean, mushroom, underworld |
| `byte` | `IceBackStyle` | |
| `byte` | `JungleBackStyle` | |
| `byte` | `HellBackStyle` | |
| `float` | `WindSpeedTarget` | |
| `byte` | `NumClouds` | |
| `int` | `TreeX` | 3 values |
| `byte` | `TreeStyle` | 4 values |
| `int` | `CaveBackX` | 3 values |
| `byte` | `CaveBackStyle` | 4 values |
| `byte` | `TreeTopData` | 13 tree top styles, areas in the order of `TreeBg` |
| `float` | `MaxRaining` | rain strength, 0 when it is not raining |
| `byte` | `EventFlags1` | see below, also for the next nine |
| `byte` | `EventFlags2` | |
| `byte` | `EventFlags3` | |
| `byte` | `EventFlags4` | |
| `byte` | `EventFlags5` | |
| `byte` | `EventFlags6` | |
| `byte` | `EventFlags7` | |
| `byte` | `EventFlags8` | |
| `byte` | `EventFlags9` | |
| `byte` | `EventFlags10` | |
| `byte` | `SkyblockFlags` | only if `HasSkyblockFlags`; see below |
| `byte` | `SundialCooldown` | |
| `byte` | `MoondialCooldown` | |
| `short` | `OreTierCopper` | tile type the world uses for this tier, likewise for the next six |
| `short` | `OreTierIron` | |
| `short` | `OreTierSilver` | |
| `short` | `OreTierGold` | |
| `short` | `OreTierCobalt` | |
| `short` | `OreTierMythril` | |
| `short` | `OreTierAdamantite` | |
| `sbyte` | `InvasionType` | |
| `ulong` | `LobbyId` | 0 without a lobby |
| `float` | `SandstormSeverity` | the severity the sandstorm is heading to |
| `byte` | count | number of extra spawn points |
| `ExtraSpawnPointData` | `ExtraSpawnPoints` | for every spawn point: `short` x, `short` y |
| `short` | `DungeonX` | since 326 |
| `short` | `DungeonY` | since 326 |

| Flags | Bits |
| --- | --- |
| EventFlags1 | 0 shadow orb smashed, 1 Eye of Cthulhu down, 2 Eater of Worlds or Brain of Cthulhu down, 3 Skeletron down |
| | 4 hardmode (`HardMode`), 5 Clown down, 6 server side characters (`ServerSideCharacter`), 7 Plantera down |
| EventFlags2 | 0 Destroyer down, 1 Twins down, 2 Skeletron Prime down, 3 any mechanical boss down, 4 cloud background active |
| | 5 crimson world (`Crimson`), 6 Pumpkin Moon, 7 Frost Moon |
| EventFlags3 | 0 unused, 1 fast forward to dawn, 2 slime rain, 3 King Slime down, 4 Queen Bee down, 5 Duke Fishron down |
| | 6 Martians down, 7 Lunatic Cultist down |
| EventFlags4 | 0 Moon Lord down, 1 Pumpking down, 2 Mourning Wood down, 3 Ice Queen down, 4 Santa-NK1 down, 5 Everscream down |
| | 6 Golem down, 7 party |
| EventFlags5 | 0 pirates down, 1 Frost Legion down, 2 goblins down, 3 sandstorm, 4 Old One's Army running |
| | 5 to 7 Old One's Army tiers 1 to 3 beaten |
| EventFlags6 | 0 Advanced Combat Techniques used, 1 lantern night, 2 to 5 Solar, Vortex, Nebula, Stardust pillar down |
| | 6 Halloween for today, 7 Christmas for today |
| EventFlags7 | 0 cat bought, 1 dog bought, 2 bunny bought, 3 free cake, 4 drunk world, 5 Empress of Light down |
| | 6 Queen Slime down, 7 for the worthy world |
| EventFlags8 | 0 tenth anniversary world, 1 don't starve world, 2 Deerclops down, 3 not the bees world, 4 remix world |
| | 5 blue slime unlocked, 6 Advanced Combat Techniques volume two used, 7 Peddler's Satchel used |
| EventFlags9 | 0 to 6 green, old, purple, rainbow, red, yellow, copper slime unlocked, 7 fast forward to dusk |
| EventFlags10 | 0 no traps world, 1 zenith world, 2 Truffle unlocked, 3 vampire seed, 4 infected seed |
| | 5 team based spawns seed, 6 skyblock world, 7 dual dungeons seed |
| SkyblockFlags | 0 `SkyblockLowTiles`, 1 `ForceHalloweenForever`, 2 `ForceXMasForever`, 3 `MoreLightningSeed` |
| | 4 `NoLightningSeed`, 5 `NoSpidersSeed` |

Clients read bits 1 to 4 of `SkyblockFlags` since 325 and bit 5 since 329. When the end of a packet fits no known layout, `TailData` keeps it and `Protocol` is `UnknownProtocol`.

### 8 RequestTileData

Client to server. Asks for the world around the spawn point. The server sends the world info, tile sections and objects, then packet 49.

| Type | Field | Notes |
| --- | --- | --- |
| `int` | `X` | tile of the player's own spawn, -1 for none |
| `int` | `Y` | tile of the player's own spawn, -1 for none |
| `byte` | `Team` | team spawn worlds also send this team's spawn area, 0 for no team |

### 9 Status

Server to client. A progress line on the joining screen.

| Type | Field | Notes |
| --- | --- | --- |
| `int` | `StatusMax` | added to the number of messages the client expects |
| `NetworkText` | `StatusTextValue` | `StatusText` is the same as a plain string |
| `byte` | `Flags` | bit 0 hides the percentage, bit 1 gives the text shadows |

### 10 TileSendSection

Server to client. A rectangle of tiles with its chests, signs and tile entities, which the client puts into its world.

The whole payload is one raw deflate stream, `TileSectionCompression` unpacks and packs it. Inside it:

| Type | Field | Notes |
| --- | --- | --- |
| `int` | `StartX` | left tile |
| `int` | `StartY` | top tile |
| `short` | `Width` | in tiles |
| `short` | `Height` | in tiles |
| `TileSectionCellData` | `Tiles` | row by row, runs of equal tiles, see below |
| `short` | count | number of chests |
| `TileSectionChestData` | `Chests` | for every chest: `short` id, `short` x, `short` y, `string` name |
| `short` | count | number of signs |
| `TileSectionSignData` | `Signs` | for every sign: `short` id, `short` x, `short` y, `string` text |
| `short` | count | number of tile entities |
| `TileSectionTileEntityEntry` | `TileEntities` | for every one: `byte` kind, `int` id, `short` x, `short` y, then the [data of its kind](#tile-entities) |

A tile is up to four header bytes, then only the values they announce, in this order:

| Value | Type | Present when |
| --- | --- | --- |
| header 1 | byte | always |
| header 2 | byte | header 1 bit 0 |
| header 3 | byte | header 2 bit 0 |
| header 4 | byte | header 3 bit 0 |
| tile type | byte, or ushort with header 1 bit 5 | header 1 bit 1 (the tile is active) |
| frame x, frame y | short, short | active and the type is frame important |
| tile paint | byte | active and header 3 bit 3 |
| wall type, low byte | byte | header 1 bit 2 |
| wall paint | byte | wall and header 3 bit 4 |
| liquid amount | byte | header 1 bits 3 and 4 are not zero |
| wall type, high byte | byte | header 3 bit 6 |
| repeats | byte with header 1 bit 6, short with bit 7 | how many more tiles equal this one |

| Bits | Meaning |
| --- | --- |
| header 1 bits 3-4 | liquid: 1 water, 2 lava, 3 honey |
| header 2 bits 1, 2, 3 | the first three wire colors (`Wire`, `Wire2`, `Wire3`) |
| header 2 bits 4-6 | 1 half brick, 2 to 5 slope 1 to 4 |
| header 3 bits 1, 2 | actuator, actuated |
| header 3 bit 5 | fourth wire |
| header 3 bit 7 | the liquid is shimmer, header 1 then says water |
| header 4 bits 1, 2 | invisible block, invisible wall |
| header 4 bits 3, 4 | full bright block, full bright wall |

Tile types 423, 520, 723 and 724 are never run together. A chest, sign or tile entity belongs to the top left tile of its object.

### 11 TileFrameSection

Server to client. Makes the client reframe a block of sections. The game still reads it but no longer sends it.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `StartX` | first section column |
| `short` | `StartY` | first section row |
| `short` | `Width` | last section column, included |
| `short` | `Height` | last section row, included |

### 12 SpawnPlayer

Both ways. A player enters the world or respawns. The server passes it on. The first one completes the join.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | |
| `short` | `SpawnX` | tile of the player's own spawn, -1 for none |
| `short` | `SpawnY` | tile of the player's own spawn, -1 for none |
| `int` | `RespawnTimer` | ticks, above 0 the player is still dead |
| `short` | `NumberOfDeathsPvE` | |
| `short` | `NumberOfDeathsPvP` | |
| `byte` | `Team` | |
| `byte` | `PlayerSpawnContext` | 0 revived, 1 entering the world, 2 recalled by an item, 3 team change |

### 13 PlayerUpdate

Both ways. Controls, position and movement state of a player. The server passes it on.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | |
| `byte` | flags | bits 0-5: `ControlUp`, `ControlDown`, `ControlLeft`, `ControlRight`, `ControlJump`, `ControlUseItem` |
| `byte` | flags | bit 0 `Pulley`, bit 1 `PulleyDir` is 2, bit 2 `HasVelocity`, bit 3 `VortexStealthActive` |
| `byte` | flags | bits 0-3: `TryKeepingHoveringUp`, `IsVoidVaultEnabled`, `IsSitting`, `DownedDD2` |
| `byte` | flags | bits 0-3: `IsSleeping`, `AutoReuseAllWeapons`, `ControlDownHold`, `IsOperatingAnotherEntity` |
| `byte` | `SelectedItem` | selected inventory slot |
| `float` | `PositionX` | pixels |
| `float` | `PositionY` | pixels |
| `float` | `VelocityX` | only if `HasVelocity` |
| `float` | `VelocityY` | only if `HasVelocity` |
| `ushort` | `MountType` | only if `MountActive` |
| `float` | `PotionReturnOrigX` | only if `HasPotionOfReturn` |
| `float` | `PotionReturnOrigY` | only if `HasPotionOfReturn` |
| `float` | `PotionReturnHomeX` | only if `HasPotionOfReturn` |
| `float` | `PotionReturnHomeY` | only if `HasPotionOfReturn` |
| `float` | `CameraTargetX` | only if `HasCameraTarget` |
| `float` | `CameraTargetY` | only if `HasCameraTarget` |

The upper bits of the four flags bytes:

| Byte | Bits |
| --- | --- |
| first | 6 `Direction` is 1 (right), 7 `ControlDash` (since 325) |
| second | 4 `GravDir` is 1, 5 `ShieldRaised`, 6 `Ghost`, 7 `MountActive` |
| third | 4 `IsPetting`, 5 `IsPetSmall`, 6 `HasPotionOfReturn`, 7 `TryKeepingHoveringDown` |
| fourth | 4 `ControlUseTile`, 5 `HasCameraTarget`, 6 `LastItemUseAttemptSuccess`, 7 `AccSnappingStoneLightUp` (since 325) |

### 14 PlayerActive

Server to client. Says whether a player slot is in use.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | |
| `byte` | `Active` | 1 for active |

### 15 Unknown15Packet

Unused. No payload.

### 16 PlayerHp

Both ways. Life of a player. The server takes it for the sender and passes it on.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | |
| `short` | `StatLife` | 0 or below means dead |
| `short` | `StatLifeMax` | the receiver raises values below 20 to 20 |

### 17 Tile

Both ways. One change to a tile, wall or wire. The receiver applies it, the server then passes it on.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `Action` | `TileManipulationAction`, see below |
| `short` | `TileX` | |
| `short` | `TileY` | |
| `short` | `Value` | tile or wall type, slope, or 1 for a hit that does not break |
| `byte` | `Style` | place style |

| Action | Name |
| --- | --- |
| 0 | `KillTile` |
| 1 | `PlaceTile` |
| 2 | `KillWall` |
| 3 | `PlaceWall` |
| 4 | `KillTileNoItem` |
| 5 | `PlaceWire` |
| 6 | `KillWire` |
| 7 | `PoundTile` |
| 8 | `PlaceActuator` |
| 9 | `KillActuator` |
| 10 | `PlaceWire2` |
| 11 | `KillWire2` |
| 12 | `PlaceWire3` |
| 13 | `KillWire3` |
| 14 | `SlopeTile` |
| 15 | `FrameTrack` |
| 16 | `PlaceWire4` |
| 17 | `KillWire4` |
| 18 | `PokeLogicGate` |
| 19 | `Actuate` |
| 20 | `TryKillTile` |
| 21 | `ReplaceTile` |
| 22 | `ReplaceWall` |
| 23 | `PoundTileAndSetSlope` |

For `TryKillTile` the server sends the packet back with `Value` 1 if the tile is still there.

### 18 TimeSet

Server to client. The time of day.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `DayTime` | 1 for day |
| `int` | `Time` | time since dawn or dusk |
| `short` | `SunModY` | |
| `short` | `MoonModY` | |

### 19 DoorUse

Both ways. A door, trap door or tall gate opening or closing. The server applies it and passes it on.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `Action` | |
| `short` | `TileX` | |
| `short` | `TileY` | |
| `byte` | `DirectionFlag` | door: 1 right, 0 left; trap door: 1 if the player is above |

| Action | Meaning |
| --- | --- |
| 0 | open a door |
| 1 | close a door |
| 2 | open a trap door |
| 3 | close a trap door |
| 4 | open a tall gate |
| 5 | close a tall gate |

### 20 TileSendSquare

Both ways. A rectangle of tiles. The receiver overwrites its tiles with it, the server then passes it on.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `TileX` | left column |
| `short` | `TileY` | top row |
| `byte` | `Width` | |
| `byte` | `Height` | |
| `byte` | `ChangeType` | `TileChangeType`, for the effect to play, see below |
| `TileSquareCellData` | `Tiles` | for every tile, column by column |

Change types name the liquids that met: 0 none, 1 lava and water, 2 honey and water, 3 honey and lava, 4 shimmer and water, 5 shimmer and lava, 6 shimmer and honey.

A `TileSquareCellData`:

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | flags | bit 0 `IsActive`, 2 has wall, 3 has liquid, 4 `Wire`, 5 `HalfBrick`, 6 `Actuator`, 7 `InActive` |
| `byte` | flags | bit 0 `Wire2`, 1 `Wire3`, 2 has tile color, 3 has wall color, 4 to 6 `Slope`, 7 `Wire4` |
| `byte` | flags | bit 0 `FullbrightBlock`, 1 `FullbrightWall`, 2 `InvisibleBlock`, 3 `InvisibleWall` |
| `byte` | `TileColor` | only if the tile color bit is set |
| `byte` | `WallColor` | only if the wall color bit is set |
| `ushort` | `TileType` | only if `IsActive` |
| `short` | `FrameX` | only if `IsActive` and the tile type keeps its frame |
| `short` | `FrameY` | only if `FrameX` is sent |
| `ushort` | `WallType` | only if it has a wall |
| `byte` | `LiquidAmount` | only if it has liquid |
| `byte` | `LiquidType` | only if it has liquid |

### 21 ItemDrop

Both ways. The state of an item in the world. Clients send it for items reserved for them, or to create one.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `ItemIndex` | 400 from a client creates a new item |
| `float` | `PositionX` | |
| `float` | `PositionY` | |
| `float` | `VelocityX` | |
| `float` | `VelocityY` | |
| `short` | `Stack` | |
| `byte` | `Prefix` | |
| `byte` | flags | bit 0 `NoGrabDelay`, bit 1 `HasFlag1`, bit 2 `HasShimmerData`, bit 3 `HasEnemyTakeDelay` |
| `short` | `ItemType` | 0 for no item |
| `bool` | `Shimmered` | only if `HasShimmerData` |
| `float` | `ShimmerTime` | only if `HasShimmerData` |
| `byte` | `EnemyTakeDelay` | only if `HasEnemyTakeDelay` |

From a client, bits 0 and 1 together say who may take a new item: 0 no rule, 1 reserved for the sender, 2 the sender waits, 3 everyone waits. When the item is gone the server sends packet 151 instead. Until 324 the packet ends at `ItemType`.

### 22 ItemOwner

Server to client. Which player an item in the world is reserved for, with its position.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `ItemIndex` | |
| `byte` | `Owner` | player index |
| `7-bit int` | `TimeToKeepReservation` | since 325 |
| `byte` | `GrabDelayPlayer` | since 325 |
| `7-bit int` | `GrabDelayTime` | since 325 |
| `float` | `PositionX` | |
| `float` | `PositionY` | |

### 23 NpcUpdate

Server to client. The full state of one NPC slot, the client creates, updates or removes the NPC from it.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `NpcIndex` | |
| `byte` | `Generation` | since 325, a new value rebuilds the NPC in the slot |
| `float` | `PositionX` | top left plus anchor times size, the anchor is zero for all but King Slime |
| `float` | `PositionY` | |
| `float` | `VelocityX` | |
| `float` | `VelocityY` | |
| `ushort` | `Target` | 65535 for none |
| `byte` | flags | bit 0 `Direction` is 1, 1 `DirectionY` is 1, 2 to 5 `HasAi`, 6 `SpriteDirection` is 1, 7 `FullLife` |
| `byte` | flags | bit 0 `HasPlayerCount`, 1 `SpawnedFromStatue`, 2 `HasStrengthMultiplier`, 3 `ForceReset`, 4 `ShimmerTransparent` |
| `float` | `Ai` | for every set bit of `HasAi` |
| `short` | `NpcNetId` | |
| `byte` | `PlayerCount` | only if `HasPlayerCount` |
| `float` | `StrengthMultiplier` | only if `HasStrengthMultiplier` |
| `byte` | size | only if not `FullLife`; 1, 2 or 4: how wide `Life` is |
| `bytes` | `Life` | only if not `FullLife`; `sbyte`, `short` or `int` by the size; 0 or less removes the NPC |
| `byte` | `ReleaseOwner` | only for NPC types that can be caught |

Until 324 the first two fields were a single `short` with the index.

### 24 NpcStrike

Both ways. A melee hit on an NPC. Unused since 325.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `NpcIndex` | |
| `byte` | `PlayerSlot` | |

### 25 Unused25Packet

Unused. No payload.

### 26 Unused26Packet

Unused. No payload.

### 27 ProjectileUpdate

Both ways. The state of a projectile, it is created if the key is unknown. The server passes it on.

| Type | Field | Notes |
| --- | --- | --- |
| `ProjectileKey` | `Key` | the server drops it unless the spawner is the sender |
| `float` | `PositionX` | |
| `float` | `PositionY` | |
| `float` | `VelocityX` | |
| `float` | `VelocityY` | |
| `short` | `Type` | the server drops hostile types |
| `byte` | flags | bit 0 `HasAi0`, 1 `HasAi1`, 2 `HasFlags2`, 3 `HasBannerId`, 4 `HasDamage`, 5 `HasKnockback`, 6 `HasOriginalDamage` |
| `byte` | flags | only if `HasFlags2`; bit 0 `HasAi2`, bit 1 `UpdateExisting`, bit 2 `SpawnRequest` |
| `float` | `Ai0` | only if `HasAi0` |
| `float` | `Ai1` | only if `HasAi1` |
| `ushort` | `BannerId` | only if `HasBannerId` |
| `short` | `Damage` | only if `HasDamage` |
| `float` | `Knockback` | only if `HasKnockback` |
| `short` | `OriginalDamage` | only if `HasOriginalDamage` |
| `float` | `Ai2` | only if `HasAi2` |

Until 324 the packet started with a `short` identity, had a `byte` owner before the type, and flag bit 7 announced a `short` UUID before `Ai2`. `UpdateExisting` and `SpawnRequest` are read since 1.4.6.2.

### 28 NpcDamage

Both ways. A hit on an NPC. The server answers the sender with packet 162, applies the hit and passes it on.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `NpcIndex` | |
| `byte` | `Generation` | since 325, the server ignores the hit unless it matches packet 23 |
| `short` | `Damage` | below 0 removes the NPC, only from the server |
| `float` | `Knockback` | |
| `byte` | `HitDirection` | direction plus 1 |
| `byte` | `Crit` | 1 for a critical hit |

Until 324 the first two fields were a single `short` with the index.

### 29 ProjectileDestroy

Both ways. A projectile dying. The server drops it unless the spawner is the sender, then passes it on.

| Type | Field | Notes |
| --- | --- | --- |
| `ProjectileKey` | `Key` | |
| `float` | `PositionX` | not finite: removed without death effects |
| `float` | `PositionY` | |

Until 324 the packet was a `short` identity and a `byte` owner.

### 30 PlayerHostile

Both ways. A player turns PvP on or off. The server passes it on and announces it in chat.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | the server uses the sender's own slot |
| `bool` | `Hostile` | |

### 31 ChestOpen

Client to server. A player wants to open the chest at a tile. The server sends the contents unless it is in use.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `TileX` | |
| `short` | `TileY` | |

### 32 ChestItem

Both ways. One slot of a chest. The server stores it and passes it on.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `ChestIndex` | |
| `byte` | `Slot` | |
| `short` | `Stack` | |
| `byte` | `Prefix` | |
| `short` | `ItemNetId` | item type, 0 for empty |

### 33 ChestName

Both ways. Opens or closes a chest on the client, and tells the server the chest or name a player has now.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `ChestIndex` | -1 for none |
| `short` | `ChestX` | |
| `short` | `ChestY` | |
| `byte` | `NameLength` | 0 name unchanged, 1 to 20 a name follows, 255 name cleared |
| `string` | `Name` | only if `NameLength` is 1 to 20 |

### 34 PlaceChestPacket

Both ways. Placing or removing a chest or dresser. A client asks, the server does it and tells everyone.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `Action` | `ChestOperation`: 0 place chest, 1 remove chest, 2 and 3 the same for a dresser, 4 and 5 for a chest of tile type 467 |
| `short` | `TileX` | |
| `short` | `TileY` | |
| `short` | `Style` | |
| `short` | `ChestIndex` | from the server, -1 if placing failed; a client sends 0 |

### 35 EffectHealPacket

Both ways. Shows the healing number over a player. The server passes it on.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | |
| `short` | `HealAmount` | |

### 36 PlayerZones

Both ways. The biomes a player is in. The server passes it on.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | |
| `byte` | `Zone1` | see below |
| `byte` | `Zone2` | |
| `byte` | `Zone3` | |
| `byte` | `Zone4` | |
| `byte` | `Zone5` | |
| `byte` | `TownNpcs` | town NPCs near the player |

| Byte | Bits 0 to 7 |
| --- | --- |
| Zone1 | dungeon, corruption, hallow, meteor, jungle, snow, crimson, water candle |
| Zone2 | peace candle, solar, vortex, nebula, stardust pillar, desert, glowing mushroom, underground desert |
| Zone3 | space, surface, underground, cavern, underworld height, beach, rain, sandstorm |
| Zone4 | Old One's Army, granite, marble, hive, gem cave, Lihzahrd temple, graveyard, shadow candle |
| Zone5 | bit 0 shimmer |

### 37 PasswordRequiredPacket

Server to client. The server has a password. The client asks the player for it and answers with packet 38. No payload.

### 38 PasswordSendPacket

Client to server. The password. The server answers with packet 3, or kicks the client when it is wrong.

| Type | Field | Notes |
| --- | --- | --- |
| `string` | `Password` | |

### 39 RemoveItemOwnerPacket

Both ways. The server asks the owner of an item to give it up, and the owner answers with the same packet.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `ItemIndex` | |
| `bool` | `ForceAssignToServer` | since 325; from a client, true leaves the item with the server |

Until 324 the packet was the index alone.

### 40 NpcTalkPacket

Both ways. The NPC a player is talking to. The server passes it on.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | the server uses the sender's own slot |
| `short` | `NpcIndex` | -1 for none |

### 41 PlayerAnimation

Both ways. Rotation and swing of the held item. The server passes it on.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | |
| `float` | `ItemRotation` | |
| `short` | `ItemAnimation` | ticks left of the swing |
| `short` | `ItemAnimationMax` | since 329; length of the whole swing |

`ItemAnimationMax` is null when the payload ends before it, as it does until 326.

### 42 PlayerMana

Both ways. Mana of a player. The server stores it for the sender and does not pass it on.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | |
| `short` | `StatMana` | |
| `short` | `StatManaMax` | |

### 43 EffectMana

Both ways. Shows the mana number over a player. The server passes it on.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | |
| `short` | `Amount` | |

### 44 Unknown44Packet

Unused. No payload.

### 45 PlayerTeam

Both ways. Team of a player. The server passes it on and tells the old and new team in chat.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | |
| `byte` | `Team` | 0 none, 1 red, 2 green, 3 blue, 4 yellow, 5 pink |

### 46 SignRead

Client to server. A player wants to read a sign. The server answers with packet 47.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `TileX` | |
| `short` | `TileY` | |

### 47 SignNew

Both ways. The text of a sign. A client opens it, the server stores it and passes a changed text on.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `SignIndex` | |
| `short` | `TileX` | |
| `short` | `TileY` | |
| `string` | `Text` | |
| `byte` | `PlayerSlot` | the player who opens it |
| `byte` | `Flags` | bit 0: do not open the sign |

### 48 LiquidSet

Both ways. Liquid on one tile, sent after using a bucket. The server passes on only an amount of 0.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `TileX` | |
| `short` | `TileY` | |
| `byte` | `LiquidAmount` | |
| `byte` | `LiquidType` | |

### 49 PlayerSpawnSelf

Server to client. Sent at the end of the world download. The client spawns its player. No payload.

### 50 PlayerBuffs

Both ways. All active buffs of a player, without their times. The server passes it on.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | |
| `ushort` | `BuffTypes` | every buff id, then a 0; at most 44 |

### 51 NpcSpecial

Both ways. A one-off action. The server does it or passes it on.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `EntitySlot` | a player, for action 4 an NPC; the server uses the sender's own slot |
| `byte` | `Action` | |

| Action | Meaning |
| --- | --- |
| 1 | spawn Skeletron, sent to the server |
| 2 | play the item sound at the player, passed on |
| 3 | use the Enchanted Sundial, sent to the server |
| 4 | Big Mimic smoke, sent to clients |
| 5 | count a kill of the Torch God in the bestiary, sent to the server |
| 6 | use the Enchanted Moondial, sent to the server |
| 10 | the free cake was taken, since 329 |

### 52 ChestUnlock

Both ways. Unlocks or locks what stands at a tile. The server does it, passes it on and sends the tiles.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `Action` | 1 unlock a chest, 2 unlock a door, 3 lock a chest |
| `short` | `TileX` | |
| `short` | `TileY` | |

### 53 NpcAddBuff

Client to server. Puts a buff on an NPC. The server then sends packet 54 to everyone.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `NpcIndex` | |
| `ushort` | `BuffType` | |
| `short` | `Time` | ticks |

### 54 NpcUpdateBuff

Server to client. All buffs of an NPC, replacing the client's list.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `NpcIndex` | |
| `ushort` | type | for every buff, then a single 0 |
| `ushort` | time | for every buff, ticks |

The pairs are `Buffs`, a list of `NpcBuffEntry`.

### 55 PlayerAddBuff

Both ways. Gives another player a buff. The server forwards it to that player only, for PvP buffs while both use PvP.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | the player who gets the buff |
| `ushort` | `BuffType` | |
| `int` | `Time` | ticks |

### 56 UpdateNpcName

Both ways. A client asks for the name of a town NPC and the server answers.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `NpcIndex` | |
| `string` | `GivenName` | only from the server |
| `int` | `TownNpcVariationIndex` | only from the server |

### 57 UpdateGoodEvil

Server to client. How much of the world is hallow, corruption and crimson.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `Good` | hallow |
| `byte` | `Evil` | corruption |
| `byte` | `Blood` | crimson |

### 58 PlayHarp

Both ways. A note played on an instrument. The server passes it on, clients play the sound of the held instrument.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | |
| `float` | `Pitch` | |

### 59 HitSwitch

Both ways. A switch or other wire trigger was used. The receiver runs the wiring, the server passes it on.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `TileX` | |
| `short` | `TileY` | |

### 60 UpdateNpcHome

Both ways. Where a town NPC lives. A client asks for a change, the server tells where the NPC lives.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `NpcIndex` | |
| `short` | `HomeTileX` | |
| `short` | `HomeTileY` | |
| `byte` | `Mode` | from the server: 1 homeless, 2 assigns the room; from a client: 1 evicts, otherwise moves |

### 61 SpawnBossOrInvasion

Client to server. Summons a boss, starts an event or uses a license.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `PlayerSlot` | the player a boss spawns at |
| `short` | `SpawnType` | an allowed boss type, or a negative code |

| SpawnType | Meaning |
| --- | --- |
| -1, -2, -3 | goblin army, Frost Legion, pirates |
| -4, -5, -6 | Pumpkin Moon, Frost Moon, solar eclipse |
| -7, -8, -10 | Martian invasion, Moon Lord countdown, blood moon |
| -11, -17, -18 | Advanced Combat Techniques, volume two, Peddler's Satchel |
| -12, -13, -14, -15 | cat, dog, bunny and blue slime license |
| -16, -19 | Mechdusa, slime rain |

### 62 PlayerDodge

Both ways. A player dodged a hit. The server passes it on.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | |
| `byte` | `DodgeType` | 1 ninja, 2 shadow, 4 Brain of Confusion, 5 mystic sash |

### 63 PaintTile

Both ways. Paints or coats a tile. The server passes it on.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `TileX` | |
| `short` | `TileY` | |
| `byte` | `PaintColor` | paint or coating id |
| `byte` | `PaintMode` | 0 paint, otherwise coating |

### 64 PaintWall

Both ways. Paints or coats a wall. The server passes it on.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `TileX` | |
| `short` | `TileY` | |
| `byte` | `PaintColor` | paint or coating id |
| `byte` | `PaintMode` | 0 paint, otherwise coating |

### 65 Teleport

Both ways. Teleports a player or an NPC. A client the server teleports answers with kind 3.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `Flags` | bits 0-1 kind, see below; bit 2 keep the current position; bit 3 extra info follows |
| `short` | `EntityId` | player or NPC index; the server uses the sender's own slot |
| `float` | `PositionX` | pixels |
| `float` | `PositionY` | pixels |
| `byte` | `Style` | which effect to play |
| `int` | `ExtraInfo` | only if bit 3 of `Flags` |

| Kind | Meaning |
| --- | --- |
| 0 | teleport a player, passed on by the server |
| 1 | teleport an NPC |
| 2 | a client teleports to a player, the server moves it, tells everyone and announces it in chat |
| 3 | a client confirms a teleport the server sent |

### 66 PlayerHealOther

Both ways. Heals another player. The server passes it on.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | the player who is healed |
| `short` | `Amount` | ignored unless above 0 |

### 67 ProxyPlaceholderPacket

Both ways. Not part of the game: a message between a proxy and the servers behind it.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `Kind` | `ProxyPlaceholderKind`: 0 real client ip, 1 switch server, 2 switch server manually |
| `string` | `Text` | only for kinds 0 to 2 |
| `ushort` | `Port` | only for kind 2 |

### 68 ClientUuid

Client to server. Sent while joining, after packet 4. The game's server reads the value and drops it.

| Type | Field | Notes |
| --- | --- | --- |
| `string` | `Uuid` | |

### 69 ChestNameUpdate

Both ways. The name of the chest at a tile. The server sends it when a chest is renamed or a client asks.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `ChestIndex` | -1 from a client: find the chest by the tile |
| `short` | `TileX` | |
| `short` | `TileY` | |
| `string` | `Name` | written even when empty |

### 70 CatchNpc

Client to server. A player caught an NPC with a net.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `NpcIndex` | |

Until 324 a `byte` with the player slot followed.

### 71 ReleaseNpc

Client to server. A player lets a caught critter go.

| Type | Field | Notes |
| --- | --- | --- |
| `int` | `TileX` | pixels |
| `int` | `TileY` | pixels |
| `short` | `NpcNetId` | NPC type |
| `byte` | `Style` | |

### 72 TravellingMerchantInventory

Server to client. What the travelling merchant sells.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `Slots` | 40 item types |

### 73 TeleportationPotion

Client to server. Asks the server to teleport the sender to a place it picks.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `Action` | 0 Teleportation Potion, 1 Magic Conch, 2 Demon Conch, 3 Shellphone spawn, 4 no space |

### 74 AnglerQuest

Server to client. Today's angler quest.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `QuestId` | index of the quest |
| `bool` | `Finished` | this player already handed it in today |

### 75 CompleteAnglerQuest

Client to server. The sender handed in today's quest, the server remembers the name. No payload.

### 76 NumberOfAnglerQuestsCompleted

Both ways. Angler and golf totals of a player. The server passes it on.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | |
| `int` | `AnglerQuestsFinished` | |
| `int` | `GolferScoreAccumulated` | |

### 77 TemporaryAnimation

Server to client. Plays a short tile animation.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `AnimationType` | |
| `ushort` | `TileType` | |
| `short` | `TileX` | |
| `short` | `TileY` | |

### 78 ReportInvasionProgress

Server to client. The values of the invasion progress bar.

| Type | Field | Notes |
| --- | --- | --- |
| `int` | `CurrentWave` | the progress |
| `int` | `CurrentProgress` | the progress at which the bar is full |
| `sbyte` | `IconId` | |
| `sbyte` | `IconProgress` | the wave number |

### 79 PlaceObject

Both ways. Places an object larger than one tile. The server places it and passes it on.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `TileX` | |
| `short` | `TileY` | |
| `short` | `ObjectType` | tile type |
| `short` | `Style` | |
| `byte` | `Alternate` | |
| `sbyte` | `Random` | |
| `bool` | `Direction` | true for facing right |

### 80 SyncPlayerChestIndex

Server to client. Which chest another player has open.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | |
| `short` | `ChestIndex` | -1 none, -2 and -3 banks; the client ignores values below -3 |

### 81 CreateCombatText

Server to client. A floating number.

| Type | Field | Notes |
| --- | --- | --- |
| `float` | `X` | pixels |
| `float` | `Y` | pixels |
| `Color` | `Color` | |
| `int` | `Amount` | |

### 82 LoadNetModulePacket

Both ways. Carries one net module, their layouts are in [net-modules.md](net-modules.md).

| Type | Field | Notes |
| --- | --- | --- |
| `ushort` | `ModuleId` | taken from `Module` when it is set |
| `bytes` | `Module` | the module's own bytes; `RawPayload` for a module without a class |

Module ids are the ones of 325 and later. Until 324 they differ from 5 on, `NetModuleIdMap` converts them.

### 83 NpcKillCount

Unused. No payload.

### 84 PlayerStealth

Both ways. Stealth of a player. The server passes it on.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | |
| `float` | `Stealth` | |

### 85 ForceItemIntoNearestChest

Both ways. Quick stack to nearby chests. A client sends the slots, the server answers with the chests that refused.

| Type | Field | Notes |
| --- | --- | --- |
| `int` | count | |
| `short` | `SlotIds` | only in a request, for every slot |
| `bool` | `SmartStack` | only in a request |
| `ushort` | `BlockedChestIds` | only from the server, instead of the two above, for every chest |

### 86 UpdateTileEntity

Server to client. A tile entity as the server has it now, or its removal.

| Type | Field | Notes |
| --- | --- | --- |
| `int` | `TileEntityId` | |
| `bool` | `Exists` | false removes the entity |
| `TileEntityNetworkData` | `Entity` | only if `Exists`: `byte` kind, `short` x, `short` y, then the [data of its kind](#tile-entities) |

### 87 PlaceTileEntity

Client to server. Asks to create a tile entity at a tile where there is none.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `TileX` | |
| `short` | `TileY` | |
| `byte` | `TileEntityType` | the [kind](#tile-entities) |

### 88 TweakItem

Server to client. Changes stats of an item in the world.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `ItemIndex` | |
| `byte` | flags | bit 0 `HasColor`, 1 `HasDamage`, 2 `HasKnockBack`, 3 `HasUseAnimation`, 4 `HasUseTime`, 5 `HasShoot`, 6 `HasShootSpeed` |
| `uint` | `PackedColor` | only if `HasColor` |
| `ushort` | `Damage` | only if `HasDamage` |
| `float` | `KnockBack` | only if `HasKnockBack` |
| `ushort` | `UseAnimation` | only if `HasUseAnimation` |
| `ushort` | `UseTime` | only if `HasUseTime` |
| `short` | `Shoot` | only if `HasShoot` |
| `float` | `ShootSpeed` | only if `HasShootSpeed` |
| `byte` | flags | only if bit 7 above; bit 0 `HasWidth`, 1 `HasHeight`, 2 `HasScale`, 3 `HasAmmo`, 4 `HasUseAmmo`, 5 `HasNotAmmo` |
| `ushort` | `Width` | only if `HasWidth` |
| `ushort` | `Height` | only if `HasHeight` |
| `float` | `Scale` | only if `HasScale` |
| `short` | `Ammo` | only if `HasAmmo` |
| `short` | `UseAmmo` | only if `HasUseAmmo` |
| `bool` | `NotAmmo` | only if `HasNotAmmo` |

`Width` and `Height` exist until 326, protocol 329 does not have them.

### 89 PlaceItemFrame

Client to server. Puts an item into the item frame at a tile.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `TileX` | |
| `short` | `TileY` | |
| `short` | `ItemType` | |
| `byte` | `Prefix` | |
| `short` | `Stack` | |

### 90 UpdateItemDrop

Server to client. An item that only the receiving player sees and can pick up.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `ItemIndex` | |
| `float` | `PositionX` | |
| `float` | `PositionY` | |
| `float` | `VelocityX` | |
| `float` | `VelocityY` | |
| `short` | `Stack` | |
| `byte` | `Prefix` | |
| `byte` | flags | same bits as packet 21 |
| `short` | `ItemType` | |
| `bool` | `Shimmered` | only if `HasShimmerData` |
| `float` | `ShimmerTime` | only if `HasShimmerData` |
| `byte` | `EnemyTakeDelay` | only if `HasEnemyTakeDelay` |

The server treats one from a client like packet 21. Until 324 the packet ends at `ItemType`.

### 91 EmoteBubble

Server to client. Shows, updates or removes an emote bubble.

| Type | Field | Notes |
| --- | --- | --- |
| `int` | `BubbleId` | |
| `byte` | `AnchorType` | 0 NPC, 1 player, 2 projectile, 3 none (since 329); 255 removes the bubble and ends the packet |
| `bytes` | `AnchorMeta` | NPC: `ushort`; player: `byte`; projectile: `int` key; none: nothing |
| `ushort` | `LifeTime` | |
| `byte` | `EmoteId` | |
| `short` | `Metadata` | only if `HasMetadata`, until 326 |

Until 326 `AnchorMeta` was always a `ushort`. The library picks the layout from the length and keeps it in `Protocol`.

### 92 SyncExtraValue

Both ways. Coins an NPC picked up. The server adds the amount and sends the total to everyone.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `NpcIndex` | |
| `int` | `ExtraValue` | from a client the amount added, from the server the total |
| `float` | `PositionX` | where the coin effect plays |
| `float` | `PositionY` | |

### 93 SocialHandshake

Unused. No payload.

### 94 DeprecatedPacket

Both ways. Debug commands of the game, ignored unless debug commands are enabled.

| Type | Field | Notes |
| --- | --- | --- |
| `string` | `Command` | such as "/showdebug" or "/setserverping" |
| `int` | `IntValue` | a player slot for the quick load commands |
| `float` | `FloatValue1` | argument of the command, truncated to an integer |
| `float` | `FloatValue2` | read and ignored |

### 95 KillPortal

Client to server. Asks the server to remove another player's portal. The server kills that projectile.

| Type | Field | Notes |
| --- | --- | --- |
| `ushort` | `Owner` | player slot of the portal's owner |
| `byte` | `PortalId` | which of the two portals |

### 96 PlayerTeleportPortal

Both ways. A player went through a portal. The server passes it on.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | |
| `short` | `PortalColorIndex` | color of the portal the player came out of |
| `float` | `PositionX` | pixels |
| `float` | `PositionY` | pixels |
| `float` | `VelocityX` | |
| `float` | `VelocityY` | |

### 97 NotifyPlayerNpcKilled

Server to client. Counts an NPC kill towards the client's achievements.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `NpcNetId` | |

### 98 NotifyPlayerOfEvent

Server to client. Counts a world event towards the client's achievements.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `EventId` | |

### 99 UpdateMinionTarget

Both ways. The spot a player's minions are told to stay at. The server passes it on.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | |
| `float` | `TargetX` | pixels |
| `float` | `TargetY` | pixels |

### 100 NpcTeleportPortal

Server to client. An NPC went through a portal.

| Type | Field | Notes |
| --- | --- | --- |
| `ushort` | `NpcIndex` | |
| `short` | `PortalColorIndex` | |
| `float` | `PositionX` | |
| `float` | `PositionY` | |
| `float` | `VelocityX` | |
| `float` | `VelocityY` | |

### 101 UpdateShieldStrengths

Server to client. The shield left on the four celestial pillars.

| Type | Field | Notes |
| --- | --- | --- |
| `ushort` | `Solar` | |
| `ushort` | `Vortex` | |
| `ushort` | `Nebula` | |
| `ushort` | `Stardust` | |

### 102 NebulaLevelUp

Both ways. A Nebula booster was picked up. The server sends it to every client, those nearby on the team gain the buff.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | who picked it up |
| `ushort` | `LevelType` | first buff id of the booster: 173 life, 176 mana, 179 damage |
| `float` | `PositionX` | pixels |
| `float` | `PositionY` | pixels |

### 103 MoonLordCountdown

Server to client. Ticks until the Moon Lord appears.

| Type | Field | Notes |
| --- | --- | --- |
| `int` | `MaxCountdown` | |
| `int` | `Countdown` | |

### 104 NpcShopItem

Server to client. Replaces one slot of the NPC shop the client has open. The game itself never sends it.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `Slot` | |
| `short` | `ItemType` | |
| `short` | `Stack` | |
| `byte` | `Prefix` | |
| `int` | `Value` | price in copper coins |
| `byte` | `Flags` | bit 0 `BuyOnce` |

### 105 GemLockToggle

Client to server. Turns a gem lock on or off.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `TileX` | |
| `short` | `TileY` | |
| `bool` | `Enabled` | |

### 106 PoofOfSmoke

Server to client. A puff of smoke.

| Type | Field | Notes |
| --- | --- | --- |
| `uint` | `PackedPosition` | pixels, x and y as half floats |

### 107 SmartTextMessage

Server to client. A coloured chat message wrapped to a width.

| Type | Field | Notes |
| --- | --- | --- |
| `Color` | `Color` | |
| `NetworkText` | `TextValue` | |
| `short` | `WidthLimit` | pixels |

### 108 WiredCannonShot

Server to client. A wired cannon fired, the player it is addressed to spawns the shot.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `Damage` | |
| `float` | `KnockBack` | |
| `short` | `TileX` | |
| `short` | `TileY` | |
| `short` | `Angle` | |
| `short` | `AmmoType` | kind of cannon shot |
| `byte` | `PlayerSlot` | only this player acts on it |

### 109 MassWireOperation

Client to server. Wires or cuts along a path with the Grand Design.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `StartX` | |
| `short` | `StartY` | |
| `short` | `EndX` | |
| `short` | `EndY` | |
| `byte` | `ToolMode` | bits 0 to 3 red, green, blue, yellow wire, bit 4 actuator, bit 5 cutter |

### 110 MassWireOperationPay

Server to client. Takes the wire or actuators a mass wiring used from the player's inventory.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `ItemType` | |
| `short` | `Count` | |
| `byte` | `PlayerSlot` | only this player acts on it |

### 111 ToggleParty

Client to server. Starts or ends a party. No payload.

### 112 TreeGrowFX

Both ways. Visual effects of a tree or a fairy. The server passes a tree effect on.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `Action` | 1 tree effect, 2 fairy sparkle |
| `int` | `Value1` | tree: tile x, fairy: pixel x |
| `int` | `Value2` | tree: tile y, fairy: pixel y |
| `byte` | `Value3` | tree height |
| `short` | `Value4` | tree: leaf gore, fairy: which fairy |
| `byte` | `Flag` | 1 when the tree was hit |

### 113 CrystalInvasionStart

Client to server. Places the Eternia Crystal and starts the Old One's Army.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `TileX` | |
| `short` | `TileY` | |

### 114 CrystalInvasionWipeAll

Server to client. Removes everything of the Old One's Army. No payload.

### 115 MinionAttackTargetUpdate

Both ways. The NPC a player's minions are told to attack. The server passes it on.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | |
| `short` | `TargetNpcIndex` | -1 for none |

### 116 CrystalInvasionSendWaitTime

Server to client. Ticks left before the next wave of the Old One's Army.

| Type | Field | Notes |
| --- | --- | --- |
| `int` | `WaitTime` | |

### 117 PlayerHurtV2

Both ways. A hit on a player. The server applies and passes it on, for another player only when both use PvP.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | the player who is hit |
| `PlayerDeathReasonData` | `Reason` | cause of the damage |
| `short` | `Damage` | |
| `byte` | `HitDirection` | direction plus 1 |
| `byte` | flags | bit 0 `IsCritical`, bit 1 `IsPvp`, bit 2 `IsDodgeable` (since 329) |
| `sbyte` | `HitContext` | which immunity cooldown the hit uses, -1 for the general one |

### 118 PlayerDeathV2

Both ways. A player died. The server takes it for the sender and passes it on.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | |
| `PlayerDeathReasonData` | `Reason` | cause of the death |
| `short` | `Damage` | |
| `byte` | `HitDirection` | direction plus 1 |
| `byte` | flags | bit 0 `IsPvp` |

### 119 CreateCombatTextExtended

Server to client. Floating text at a point.

| Type | Field | Notes |
| --- | --- | --- |
| `float` | `X` | pixels |
| `float` | `Y` | pixels |
| `Color` | `Color` | |
| `NetworkText` | `TextValue` | |

### 120 Emoji

Client to server. An emote of the sender. The server makes the bubble and shows it with packet 91.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | |
| `byte` | `EmoteId` | |

### 121 TileEntityDisplayDollItemSync

Both ways. One slot or the pose of a mannequin. The server applies it and passes it on.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | the server uses the sender's own slot |
| `int` | `TileEntityId` | |
| `byte` | `ItemIndex` | |
| `byte` | `Command` | `DisplayDollItemSyncCommand`: 0 equipment, 1 dye, 2 pose, 3 misc |
| `byte` | `Pose` | only if `Command` is `Pose` |
| `short` | `ItemType` | only if `Command` is not `Pose` |
| `short` | `Stack` | only if `Command` is not `Pose` |
| `byte` | `Prefix` | only if `Command` is not `Pose` |

The item is a `TileEntityItemData`, here with the stack before the prefix.

### 122 RequestTileEntityInteraction

Both ways. A player starts or stops using a tile entity. The server confirms it to everyone.

| Type | Field | Notes |
| --- | --- | --- |
| `int` | `TileEntityId` | -1 stops |
| `byte` | `PlayerSlot` | the server uses the sender's own slot |

### 123 WeaponsRackTryPlacing

Client to server. Puts an item into the weapon rack at a tile. Same as packet 89.

### 124 TileEntityHatRackItemSync

Both ways. One slot of a hat rack. The server applies it and passes it on.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | the server uses the sender's own slot |
| `int` | `TileEntityId` | |
| `byte` | `ItemIndex` | 0 or 1, plus 2 for a dye slot (`IsDyeSlot`) |
| `short` | `ItemType` | |
| `short` | `Stack` | |
| `byte` | `Prefix` | |

The item is a `TileEntityItemData`, here with the stack before the prefix.

### 125 SyncTilePicking

Both ways. Mining damage of a tile. The server passes it on and other clients show the cracks.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | |
| `short` | `TileX` | |
| `short` | `TileY` | |
| `byte` | `PickPower` | damage added to the tile, not the pickaxe power |

### 126 SyncRevengeMarker

Server to client. Adds a marker of lost coins, `Marker`.

| Type | Field | Notes |
| --- | --- | --- |
| `int` | `UniqueId` | |
| `float` | `LocationX` | |
| `float` | `LocationY` | |
| `int` | `NpcNetId` | |
| `float` | `NpcHpPercent` | |
| `int` | `NpcTypeAgainstDiscouragement` | |
| `int` | `NpcAiStyleAgainstDiscouragement` | |
| `int` | `CoinsValue` | |
| `float` | `BaseValue` | |
| `bool` | `SpawnedFromStatue` | |

### 127 RemoveRevengeMarker

Server to client. Removes a marker of lost coins.

| Type | Field | Notes |
| --- | --- | --- |
| `int` | `MarkerUniqueId` | |

### 128 LandGolfBallInCup

Both ways. A golf ball went into a cup. The server passes it to the others, who show it.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | |
| `ushort` | `CupX` | tiles |
| `ushort` | `CupY` | tiles |
| `ushort` | `ShotsTaken` | |
| `ushort` | `Par` | the projectile type of the golf ball, not a par |

### 129 FinishedConnectingToServer

Server to client. Ends the join. A client that is on a team answers with packet 45. No payload.

### 130 FishOutNpc

Client to server. Spawns an NPC the player fished up.

| Type | Field | Notes |
| --- | --- | --- |
| `ushort` | `TileX` | |
| `ushort` | `TileY` | |
| `short` | `NpcNetId` | |

### 131 TamperWithNpc

Server to client. Changes the state of an NPC.

| Type | Field | Notes |
| --- | --- | --- |
| `ushort` | `NpcIndex` | |
| `byte` | `Action` | 1 makes it immune |
| `int` | `ImmuneTime` | only if Action is 1, ticks |
| `short` | `FromWho` | only if Action is 1 |

### 132 PlayLegacySound

Server to client. Plays a sound at a point.

| Type | Field | Notes |
| --- | --- | --- |
| `float` | `X` | pixels |
| `float` | `Y` | pixels |
| `ushort` | `SoundIndex` | |
| `byte` | `Flags` | bit 0 style, bit 1 volume, bit 2 pitch |
| `int` | `Style` | only if bit 0 |
| `float` | `VolumeScale` | only if bit 1 |
| `float` | `PitchOffset` | only if bit 2 |

### 133 FoodPlatterTryPlacing

Client to server. Puts food on the plate at a tile. Same as packet 89.

### 134 UpdatePlayerLuckFactors

Both ways. What a player's luck is made of. The server passes it on.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | |
| `int` | `LadyBugLuckTimeLeft` | |
| `float` | `TorchLuck` | |
| `byte` | `LuckPotion` | |
| `bool` | `HasGardenGnomeNearby` | |
| `bool` | `BrokenMirrorBadLuck` | |
| `float` | `EquipmentBasedLuckBonus` | |
| `float` | `CoinLuck` | |
| `byte` | `KiteLuckLevel` | |

### 135 DeadPlayer

Server to client. Tells a joining client that a player is already dead, the client hides the body.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | |

### 136 SyncCavernMonsterType

Server to client. NPC types of the cavern monsters of this world.

| Type | Field | Notes |
| --- | --- | --- |
| `ushort` | `MonsterTypes` | six values, two groups of three |

### 137 RequestNpcBuffRemoval

Client to server. Asks to remove a buff from an NPC.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `NpcIndex` | |
| `ushort` | `BuffType` | |

### 138 ClientSyncedInventory

Client to server. The changes to the inventory have all been sent. The game's server ignores it. No payload.

### 139 SetCountsAsHostForGameplay

Server to client. Marks whether a player counts as the host.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | |
| `bool` | `CountsAsHost` | |

### 140 SetMiscEventValues

Both ways. One value of an event, what happens depends on the kind.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `EventType` | 0 credits roll time (server), 1 copper slime, 2 elder slime (client) |
| `int` | `Value` | ticks left for 0, else the NPC index |

### 141 RequestLucyPopup

Both ways. A line said by Lucy the Axe. The server passes it to the other players.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `MessageSource` | 0 idle, 1 storage, 2 thrown away, 3 picked up, 4 tree, 5 gem tree, 6 cactus |
| `byte` | `SubjectId` | which line |
| `float` | `VelocityX` | |
| `float` | `VelocityY` | |
| `int` | `PositionX` | pixels |
| `int` | `PositionY` | pixels |

### 142 SyncProjectileTrackers

Both ways. The projectiles that hold a player's open Flying Piggy Bank and Void Lens. The server passes it on.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | |
| `TrackedProjectileReferenceData` | `PiggyBankProjectile` | a `ProjectileKey` and the `short` projectile type, all zero for none |
| `TrackedProjectileReferenceData` | `VoidLensChestProjectile` | the same |

Until 324 each of them was a `short` owner, and unless that was -1 a `short` identity and a `short` type.

### 143 CrystalInvasionRequestedToSkipWaitTime

Client to server. Asks to start the next wave now. No payload.

### 144 RequestQuestEffect

Client to server. Makes the Dryad play her quest animation. No payload.

### 145 SyncItemsWithShimmer

Both ways. An item with its shimmer state, handled like packet 21.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `ItemIndex` | |
| `float` | `PositionX` | |
| `float` | `PositionY` | |
| `float` | `VelocityX` | |
| `float` | `VelocityY` | |
| `short` | `Stack` | |
| `byte` | `Prefix` | |
| `byte` | flags | same bits as packet 21 |
| `short` | `ItemType` | |
| `bool` | `Shimmered` | |
| `float` | `ShimmerTime` | |

Until 324. From 325 packet 21 carries this.

### 146 ShimmerActions

Server to client. A shimmer effect, or coin luck from coins thrown into shimmer.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `Action` | 0 item effect, 1 coin luck |
| `float` | `X` | pixels |
| `float` | `Y` | pixels |
| `int` | `CoinAmount` | only if Action is 1 |

### 147 PlayerLoadout

Both ways. Switches a player to a loadout. The server passes it on.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | |
| `byte` | `LoadoutIndex` | 0 to 2 |
| `ushort` | `HideVisibleAccessory` | bit n hides the accessory in slot n |

### 148 SyncItemCannotBeTakenByEnemies

Both ways. An item enemies cannot pick up yet, handled like packet 21.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `ItemIndex` | |
| `float` | `PositionX` | |
| `float` | `PositionY` | |
| `float` | `VelocityX` | |
| `float` | `VelocityY` | |
| `short` | `Stack` | |
| `byte` | `Prefix` | |
| `byte` | flags | same bits as packet 21 |
| `short` | `ItemType` | |
| `byte` | `EnemyTakeDelay` | |

Until 324. From 325 packet 21 carries this.

### 149 DeadCellsDisplayJarTryPlacing

Client to server. Puts an item into the display jar at a tile. Same as packet 89.

### 150 SpectatePlayer

Both ways. A client asks to watch a player, the server tells clients who watches whom.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | the watcher |
| `short` | `TargetPlayer` | -1 to stop |

### 151 ItemRemove

Both ways. Removes an item from the world. The server obeys only the player the item is reserved for.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `ItemIndex` | |

### 152 ItemUseSound

Both ways. Plays the use sound of a player's held item. The server passes it on.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | |

### 153 NpcDebuffDamage

Both ways. Damage a debuff did to an NPC. The server passes it to the other players.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `NpcIndex` | |
| `short` | `Damage` | |

### 154 Ping

Both ways. The server sends it straight back, the client measures the time. No payload.

### 155 SyncChestSize

Server to client. Changes how many slots a chest has.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `ChestIndex` | |
| `short` | `NewSize` | |

### 156 TELeashedEntityAnchorPlaceItem

Client to server. Puts a kite or critter on the anchor at a tile.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `TileX` | |
| `short` | `TileY` | |
| `short` | `ItemType` | |

### 157 TeamChangeFromUI

Client to server. A team picked in the menu. The server tells the others with packet 45.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | |
| `byte` | `Team` | 0 none, 1 red, 2 green, 3 blue, 4 yellow, 5 pink |

On worlds with team spawns the server also sends the spawn area of the new team, then packet 158.

### 158 ExtraSpawnSectionLoaded

Server to client. The area of the team spawn is loaded. The client moves the player there.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | |

### 159 RequestSection

Client to server. Asks for one tile section.

| Type | Field | Notes |
| --- | --- | --- |
| `ushort` | `SectionX` | in sections |
| `ushort` | `SectionY` | in sections |

### 160 ItemPosition

Server to client. Moves an item in the world.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `ItemIndex` | |
| `float` | `X` | pixels |
| `float` | `Y` | pixels |

### 161 HostToken

Client to server. Sent while joining by a client that was given a host token. If it matches, the server treats the player as the host.

| Type | Field | Notes |
| --- | --- | --- |
| `string` | `Token` | |

### 162 DamageNpcAck

Server to client. The client's NPC hit was handled, it drops the predicted damage. No payload. Since 325.

### 163 ServerInfo

Both ways. The server describes itself when a client connects. A client may send it empty to get it again. Since 329.

| Type | Field | Notes |
| --- | --- | --- |
| `int` | `ListenPort` | nothing at all is sent when `IsRequest` |
| `string` | `WorldName` | |
| `string` | `HostName` | name of the server's machine |
| `ushort` | `WorldWidth` | in tiles |
| `bool` | `IsCrimson` | |
| `int` | `GameMode` | difficulty of the world |
| `byte` | `MaxPlayers` | the client takes it over |
| `byte` | `ActivePlayers` | |
| `string` | `CrossplaySessionId` | the PC server sends it empty |
| `bool` | flags | whether the next two fields follow |
| `string` | `RemoteIp` | only if the bool above is true |
| `int` | `RemotePort` | only if the bool above is true |

The client keeps only the player limit and the remote address. Mobile clients have the message since 326.

### 164 PlayerPlatformInfo

Both ways. The platform account of a player, sent while joining. The server takes it only for the sender's own slot. Since 329.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | |
| `byte` | `Platform` | see below |
| `string` | `PlayerId` | account id, may be empty |
| `string` | `PlatformExtra` | only if `Platform` is `Switch`: account name |
| `bool` | `IsHost` | set by the server for the host's player |
| `string` | `PlatformExtra` | only if `Platform` is `GameCenter`; not read by the PC game |
| `bytes` | `ChatMask` | only if present: 32 bytes, bit n mutes slot n; not read by the PC game |

Platforms (`PlayerPlatformType`): 0 none, 1 Stadia, 2 Xbox, 3 PSN, 4 editor, 5 Switch, 6 Steam, 7 Game Center. Since 1.4.6.2 also 8 Google and, for an unknown platform, 9 PC, 10 mobile, 11 console. A PC client then sends 9.

Mobile clients have the message since 326.

### 165 CustomServerAck

Both ways. The client sends the value straight back, the game's server ignores it and never sends it first. Since 329.

| Type | Field | Notes |
| --- | --- | --- |
| `7-bit int` | `Value` | |

### 250 ProxyControlPacket

Both ways. Not part of the game: a control message with a JSON body.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `Kind` | `ProxyControlKind`: 0 event, 1 request, 2 response, 3 error, 4 ack |
| `int` | `SessionId` | session the message belongs to |
| `Guid` | `RequestId` | pairs an answer with its request |
| `string` | `Channel` | channel name |
| `string` | `Json` | message body |

## Shared types

### NetworkText

Text the client puts together in its own language.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `WireMode` | 0 literal, 1 format string, 2 localization key |
| `string` | `Text` | |
| `byte` | count | only if not literal |
| `NetworkText` | `Substitutions` | for every substitution |

### PlayerDeathReasonData

What hurt or killed a player.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | flags | bit 0 for the first field below, bit 1 for the second and so on; only the marked ones follow |
| `short` | `SourcePlayerIndex` | |
| `short` | `SourceNpcIndex` | |
| `short` | `SourceProjectileLocalIndex` | |
| `byte` | `SourceOtherIndex` | |
| `short` | `SourceProjectileType` | |
| `short` | `SourceItemType` | |
| `byte` | `SourceItemPrefix` | |
| `string` | `SourceCustomReason` | |

### ProjectileKey

One projectile, the same on every machine. A `uint`, since 325.

| Bits | Field | Notes |
| --- | --- | --- |
| 0 to 7 | `Spawner` | the player who spawned and owns it |
| 8 to 17 | `Index` | projectile slot of the spawner |
| 18 to 31 | `Generation` | counts how often the slot was reused |

### TileEntityItemData

An item on display, all zero for none.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `ItemType` | |
| `byte` | `Prefix` | |
| `short` | `Stack` | |

### Tile entities

What follows the position of a tile entity in packets 10 and 86.

| Kind | Tile entity | Data |
| --- | --- | --- |
| 0 | `TrainingDummy` | `short` NPC index, -1 without one |
| 1 | `ItemFrame` | `TileEntityItemData` |
| 2 | `LogicSensor` | in packet 10 `byte` check and `bool` on, in packet 86 nothing |
| 3 | `DisplayDoll` | `byte` equipment bits, `byte` dye bits, `byte` pose, `byte` extra bits, then a `TileEntityItemData` for every bit |
| 4 | `WeaponsRack` | `TileEntityItemData` |
| 5 | `HatRack` | `byte` bits, 0 and 1 for the hats, 2 and 3 for their dyes, then a `TileEntityItemData` for every bit |
| 6 | `FoodPlatter` | `TileEntityItemData` |
| 7 | `TeleportationPylon` | nothing |
| 8 | `DeadCellsDisplayJar` | `TileEntityItemData` |
| 9 | `KiteAnchor` | `short` item type |
| 10 | `CritterAnchor` | `short` item type |

The extra bits of a display doll are 0 the misc item, 1 the ninth equipment slot and 2 the ninth dye. Its items come as equipment, dyes, misc.
