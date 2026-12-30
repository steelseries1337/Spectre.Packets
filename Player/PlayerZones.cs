namespace Spectre.Packets.Player;

/// <summary>The biomes a player is in. The server passes it on.</summary>
[Packet((byte)PacketTypes.Zones, PacketDirection.Both)]
public sealed class PlayerZones : PacketBase
{
    public override byte Id => (byte)PacketTypes.Zones;

    public byte PlayerSlot { get; set; }

    /// <summary>Bits: dungeon, corruption, hallow, meteor, jungle, snow, crimson, water candle.</summary>
    public byte Zone1 { get; set; }

    /// <summary>Bits: peace candle, solar, vortex, nebula, stardust pillar, desert, mushroom, underground desert.</summary>
    public byte Zone2 { get; set; }

    /// <summary>Bits: space, surface, underground, cavern, underworld, beach, rain, sandstorm.</summary>
    public byte Zone3 { get; set; }

    /// <summary>Bits: Old One's Army, granite, marble, hive, gem cave, temple, graveyard, shadow candle.</summary>
    public byte Zone4 { get; set; }

    /// <summary>Bit 0 shimmer.</summary>
    public byte Zone5 { get; set; }

    /// <summary>How many town NPCs are near.</summary>
    public byte TownNpcs { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        writer.WriteByte(Zone1);
        writer.WriteByte(Zone2);
        writer.WriteByte(Zone3);
        writer.WriteByte(Zone4);
        writer.WriteByte(Zone5);
        writer.WriteByte(TownNpcs);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        Zone1 = reader.ReadByte();
        Zone2 = reader.ReadByte();
        Zone3 = reader.ReadByte();
        Zone4 = reader.ReadByte();
        Zone5 = reader.ReadByte();
        TownNpcs = reader.ReadByte();
    }
}
