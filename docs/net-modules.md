# Net modules

Packet 82 carries one of these: a `ushort` module id, then the module's own payload.
The conventions are those of [packets.md](packets.md).

The game numbers modules in the order it registers them. These are the ids since protocol 325,
`NetModuleIdMap` converts them to those of 315 to 324 and back. `LoadNetModulePacket` knows only these,
so convert the id in a packet of an older client before you parse it.

### 0 NetLiquidModulePayload

Both ways. Liquid of changed tiles, sent by the game's server.

| Type | Field | Notes |
| --- | --- | --- |
| `ushort` | `Changes` | number of tiles |
| `NetLiquidChangeData` | `Changes` | repeated for every tile |

`NetLiquidChangeData` is an `int` with x in the high 16 bits and y in the low 16, a `byte` amount and a `byte` liquid type (0 water, 1 lava, 2 honey, 3 shimmer).

### 1 NetTextModulePayload

Both ways. A chat message. The layout from a client differs from the one from the server.

| Type | Field | Notes |
| --- | --- | --- |
| `string` | `ClientCommandId` | only from a client: chat command, "Say" for plain chat |
| `string` | `ClientText` | only from a client |
| `byte` | `ServerAuthorId` | only from the server: player slot, 255 for the server |
| `NetworkText` | `ServerText` | only from the server |
| `Color` | `ServerColor` | only from the server |

Nothing on the wire says which layout follows. The class reads two strings that use up the payload as a client message and anything else as a server message.

### 2 NetPingModulePayload

Both ways. A ping on the map. The server passes it to the other players.

| Type | Field | Notes |
| --- | --- | --- |
| `float` | `PositionX` | in tiles |
| `float` | `PositionY` | in tiles |

### 3 NetAmbienceModulePayload

Server to client. Spawns a background creature near a player.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerId` | player slot |
| `int` | `Seed` | random seed |
| `byte` | `SkyEntityType` | see the list below |

Sky entity types from 0: BirdsV, Wyvern, Airship, AirBalloon, Eyeball, Meteor, BoneSerpent, Bats, Butterflies, LostKite, Vulture, PixiePosse, Seagulls, SlimeBalloons, Gastropods, Pegasus, EaterOfSouls, Crimera, Hellbats.

### 4 NetBestiaryModulePayload

Server to client. Progress of one bestiary entry.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `UnlockType` | `BestiaryUnlockType`: 0 kill, 1 sight, 2 chat |
| `short` | `NpcNetId` | npc net id |
| `7-bit int` | `KillCount` | only if `UnlockType` is 0 |

### 5 NetCreativeUnlocksModulePayload

Server to client. Sets how many of an item the client has researched. The game reads it but never sends it. Since 325.

Until 324 this was the id of the journey powers. `LoadNetModulePacket` leaves their payload raw.

| Type | Field | Notes |
| --- | --- | --- |
| `short` | `ItemId` | item type |
| `ushort` | `SacrificeCount` | the new total |

### 6 NetCreativePowersModulePayload

Both ways. State or use of a journey mode power. The server checks the sender's permission.

| Type | Field | Notes |
| --- | --- | --- |
| `ushort` | `PowerId` | `CreativePowerId` |
| `byte` | `PerPlayerToggleMessageType` | only for powers 5 and 11: 0 everyone, 1 one player |
| `bytes` | `PlayerStates` | only for everyone: 32 bytes, one bit per player, lowest bit first |
| `byte` | `PlayerSlot` | only for one player, and for power 14. The server uses the sender's slot |
| `bool` | `Enabled` | only for powers 0, 9, 10, 13 and for one player of 5 and 11 |
| `float` | `SliderValue` | only for powers 6, 7, 8, 12, 14: slider position, 0 to 1 |

Powers: 0 freeze time, 1 start day, 2 start noon, 3 start night, 4 start midnight, 5 godmode, 6 wind, 7 rain, 8 time rate, 9 freeze rain, 10 freeze wind, 11 far placement, 12 difficulty, 13 stop biome spread, 14 spawn rate. Powers 1 to 4 have nothing after the id.

### 7 NetCreativeUnlocksPlayerReportModulePayload

Both ways. A player researched items. The server passes it on and teammates get the progress.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `UserId` | player slot, the server replaces it with the sender's |
| `ushort` | `ItemId` | item type |
| `ushort` | `Amount` | number of items researched |

### 8 NetTeleportPylonModulePayload

Both ways. The server reports added and removed pylons, a client asks to travel to one.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `SubType` | `TeleportPylonSubPacketType`: 0 added, 1 removed, 2 teleport request |
| `short` | `TileX` | pylon tile |
| `short` | `TileY` | pylon tile |
| `byte` | `PylonType` | see the list below |

Pylon types: 0 forest, 1 jungle, 2 hallow, 3 cavern, 4 ocean, 5 desert, 6 snow, 7 mushroom, 8 universal, 9 underworld, 10 shimmer.

### 9 NetParticlesModulePayload

Both ways. A particle effect. The server passes it to the other players.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `ParticleType` | the game's `ParticleOrchestraType` |
| `float` | `PositionX` | in pixels |
| `float` | `PositionY` | in pixels |
| `float` | `MovementX` | movement vector |
| `float` | `MovementY` | movement vector |
| `int` | `UniqueInfoPiece` | extra data, meaning depends on the type |
| `byte` | `InvokingPlayerIndex` | player slot |

### 10 NetCreativePowerPermissionsModulePayload

Server to client. Who may use a journey mode power.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `Action` | 0, set the permission level |
| `ushort` | `PowerId` | `CreativePowerId` |
| `byte` | `PermissionLevel` | 0 locked, 1 host only, 2 everyone |

### 11 NetBannersModulePayload

Both ways. Banner kill counts and claimable banners. A client only sends claim requests.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `MessageType` | 0 full state, 1 kill count, 2 claim count, 3 claim request, 4 claim response |
| `short` | `KillCounts` | only for 0: number of entries |
| `int` | `KillCounts` | only for 0: repeated for every entry |
| `short` | `ClaimableBannerCounts` | only for 0: number of entries |
| `ushort` | `ClaimableBannerCounts` | only for 0: repeated for every entry |
| `short` | `BannerId` | only for 1 to 4 |
| `int` | `KillCount` | only for 1 |
| `ushort` | `ClaimableAmount` | only for 2 to 4 |
| `bool` | `Granted` | only for 4 |

### 12 NetCraftingRequestsModulePayload

Both ways. A client asks the server to take ingredients from chests, the server answers yes or no.

| Type | Field | Notes |
| --- | --- | --- |
| `7-bit int` | `RequestedItems` | only from a client: number of items |
| `CraftingRequestItemData` | `RequestedItems` | only from a client: repeated for every item |
| `7-bit int` | `ChestIndices` | only from a client: number of chests |
| `7-bit int` | `ChestIndices` | only from a client: repeated for every chest, negative ones are skipped |
| `bool` | `Approved` | only from the server |

`CraftingRequestItemData` is an `int` item type or recipe group and a `7-bit int` stack.

### 13 NetLeashedEntityModulePayload

Server to client. A kite or critter tied to an anchor.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `MessageType` | 0 remove, 1 full sync, 2 partial sync |
| `7-bit int` | `Slot` | entity slot |
| `7-bit int` | `EntityType` | only for 1 and 2: `LeashedEntityNetworkType` |
| `short` | `AnchorX` | only for 1: anchor tile |
| `short` | `AnchorY` | only for 1: anchor tile |
| `7-bit int` | `ProjectileType` | only for a kite in a full sync |
| `float` | `PositionX` | only for a kite, in pixels |
| `float` | `PositionY` | only for a kite, in pixels |
| `ushort` | `VelocityX` | only for a kite: half precision float |
| `ushort` | `VelocityY` | only for a kite: half precision float |
| `byte` | `Rotation` | only for a kite: 256 steps to a turn |
| `float` | `WindTarget` | only for a kite |
| `float` | `CloudAlpha` | only for a kite |
| `float` | `TimeCounter` | only for a kite |
| `7-bit int` | `NpcType` | only for a critter in a full sync |
| `float` | `SizeX` | only for a critter in a full sync |
| `float` | `SizeY` | only for a critter in a full sync |
| `ushort` | `RelativePositionX` | only for a critter: half precision float, pixels from the anchor |
| `ushort` | `RelativePositionY` | only for a critter: half precision float, pixels from the anchor |
| `bool` | `DirectionIsPositive` | only for a critter: facing right |
| `uint` | `RandomState` | only for a critter |
| `short` | `WaitTime` | only for a critter |
| `byte` | `CritterState` | only for a critter |
| `sbyte` | `TargetOffsetX` | only for a critter: target tile from the anchor |
| `sbyte` | `TargetOffsetY` | only for a critter: target tile from the anchor |
| `byte` | `ButterflyVariant` | only in a full sync of a normal butterfly |
| `byte` | `ShimmerFlyOldPositionsLength` | only in a full sync of a shimmer fly |

Entity types: 1 kite, 2 walker, 3 aquatic walker, 4 crawler, 5 snail, 6 turtle, 7 runner, 8 flyer, 9 butterfly, 10 empress butterfly, 11 hell butterfly, 12 firefly, 13 shimmer fly, 14 dragonfly, 15 crawling fly, 16 bird, 17 waterfowl, 18 fish, 19 fairy, 20 jumper, 21 water strider. Until 324 there was no aquatic walker and no turtle, and the kinds after them had lower numbers.

### 14 NetUnbreakableWallScanModulePayload

Server to client. Whether a player is surrounded by walls that cannot be broken.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | player slot |
| `bool` | `InsideUnbreakableWalls` | the new state |

## Until protocol 324

### 12 NetTagEffectStateModulePayload

Both ways. Whip tag effects of a player, only in protocols 315 to 324, where the module id is 12.

| Type | Field | Notes |
| --- | --- | --- |
| `byte` | `PlayerSlot` | the server uses the sender's slot |
| `byte` | `MessageType` | 0 full state, 1 change effect, 2 tag npc, 3 enable proc, 4 clear proc |
| `short` | `ActiveEffectType` | only for 0 and 1 |
| `SparseNpcTimeData` | `TagTimes` | only for 0: repeated for every tagged npc |
| `byte` | `TagTimesTerminator` | only for 0: ends the list, 200 |
| `SparseNpcTimeData` | `ProcTimes` | only for 0 and effects that sync procs: repeated for every npc |
| `byte` | `ProcTimesTerminator` | only if a proc list is sent: ends it, 200 |
| `byte` | `NpcIndex` | only for 2 to 4 |

`SparseNpcTimeData` is a `byte` npc index and an `int` time left. An index of 200 or more ends a list. A client gets the full state from the server and sends the other types, which the server passes on.
