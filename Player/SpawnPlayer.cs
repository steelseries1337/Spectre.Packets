namespace Spectre.Packets.Player;

/// <summary>A player enters the world or respawns. The first one from a joining client completes the join.</summary>
[Packet((byte)PacketTypes.PlayerSpawn, PacketDirection.Both)]
public sealed class SpawnPlayer : PacketBase
{
    public override byte Id => (byte)PacketTypes.PlayerSpawn;

    public byte PlayerSlot { get; set; }

    /// <summary>Tile of the player's own spawn, -1 for none.</summary>
    public short SpawnX { get; set; } = -1;
    public short SpawnY { get; set; } = -1;

    /// <summary>Ticks left until the respawn, above 0 the player is still dead.</summary>
    public int RespawnTimer { get; set; }

    public short NumberOfDeathsPvE { get; set; }
    public short NumberOfDeathsPvP { get; set; }
    public byte Team { get; set; }

    /// <summary>0 revived, 1 entering the world, 2 recalled by an item, 3 team change.</summary>
    public byte PlayerSpawnContext { get; set; } = 1;

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        writer.WriteInt16(SpawnX);
        writer.WriteInt16(SpawnY);
        writer.WriteInt32(RespawnTimer);
        writer.WriteInt16(NumberOfDeathsPvE);
        writer.WriteInt16(NumberOfDeathsPvP);
        writer.WriteByte(Team);
        writer.WriteByte(PlayerSpawnContext);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        SpawnX = reader.ReadInt16();
        SpawnY = reader.ReadInt16();
        RespawnTimer = reader.ReadInt32();
        NumberOfDeathsPvE = reader.ReadInt16();
        NumberOfDeathsPvP = reader.ReadInt16();
        Team = reader.ReadByte();
        PlayerSpawnContext = reader.ReadByte();
    }
}
