# Protocol changes

The number a client sends in packet 1 goes up when the protocol changes.

| Terraria | Protocol |
| --- | --- |
| 1.4.5.0 | 315 |
| 1.4.5.6 | 319 |
| 1.4.5.7 | 325 |
| 1.4.5.8 | 326 |
| 1.4.6, 1.4.6.1, 1.4.6.2 | 329 |

The lists below come from comparing the network code of the PC versions from 1.4.5.6 to 1.4.6.2.
Code of 1.4.5.0 was not at hand, so what is said here and in [packets.md](packets.md) about protocols until 324
is checked for 319 only.

The classes follow protocol 325 and later:

- `WorldInfo` and `EmoteBubble` read the layouts of all versions and write the one in their `Protocol` property, 329 by default.
- `PlayerAnimation.ItemAnimationMax` is null for a packet until 326 and is then left out. Set it when you build the packet for 329.
- `TweakItem.StripSizeFields()` removes the two fields that 329 no longer has.
- `NetModuleIdMap` converts module ids from and to those until 324.
- `SerializeLegacy` and `DeserializeLegacy` handle the layout until 324 of packets 21, 22, 27, 29, 39, 70, 90, 145 and 148.
- Packets 23, 28 and 142 have no such methods, their older layouts need code of your own.

## 319 to 325

| Packet | Change |
| --- | --- |
| 7 | bits 1 to 4 of the skyblock flags are new: Halloween forever, Christmas forever, more lightning, no lightning |
| 13 | two new flags: `ControlDash` and `AccSnappingStoneLightUp` |
| 21, 90 | the byte that said whether there is a grab delay became flags, shimmer state and enemy delay may follow the item type |
| 22 | a `7-bit int`, a `byte` and a `7-bit int` about the reservation and the grab delay stand before the position |
| 23, 28 | the `short` NPC index became a `byte` index and a `byte` generation |
| 23 | the position is that of the NPC's anchor, before it was always the top left corner |
| 24 | no longer read |
| 27 | starts with a `ProjectileKey` in place of the `short` identity and the `byte` owner, the `short` UUID is gone |
| 29 | a `ProjectileKey` in place of the `short` identity and the `byte` owner, then the position, which is new |
| 39 | a `bool` at the end |
| 62 | dodge type 5 |
| 70 | the `byte` player slot at the end is gone |
| 82 | module 5 (`NetCreativeUnlocksModulePayload`) is new and moves the modules 5 to 11 up by one |
| 82 | the old module 12 (`NetTagEffectStateModulePayload`) is gone |
| 82 | module 13 has the new kinds aquatic walker (3) and turtle (6), those after them moved up |
| 142 | each projectile is a `ProjectileKey` and a `short` type, before it was a `short` owner, identity and type |
| 145, 148 | gone, packet 21 carries their fields |
| 162 | new |

## 325 to 326

| Packet | Change |
| --- | --- |
| 7 | the tile of the dungeon, two `short`, at the end |

## 326 to 329

| Packet | Change |
| --- | --- |
| 7 | bit 5 of the skyblock flags: no spiders |
| 41 | a `short` with the length of the swing at the end |
| 51 | action 10, the free cake |
| 88 | width and height are gone, bits 0 and 1 of the second flags are unused |
| 91 | the anchor is written by its kind: NPC `ushort`, player `byte`, projectile `ProjectileKey`; kind 3 has none, the metadata is gone |
| 117 | flag bit 2, the hit can be dodged |
| 163, 164, 165 | new on PC |

1.4.6.1 changed nothing on the wire. In 1.4.6.2 two flags of packet 27 are new (`UpdateExisting` and `SpawnRequest`),
packet 164 has the platforms 8 to 11, and a PC client sends 9 there.

## Number of ids

An older client does not know the ids a newer version added at the end.

| Protocol | Items | NPCs | Projectiles | Tiles | Walls | Buffs |
| --- | --- | --- | --- | --- | --- | --- |
| 319 | 6147 | 697 | 1111 | 753 | 367 | 389 |
| 325, 326 | 6196 | 697 | 1136 | 754 | 367 | 401 |
| 329 | 6196 | 697 | 1137 | 754 | 367 | 401 |
