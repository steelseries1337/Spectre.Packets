namespace Spectre.Packets.Npc;

/// <summary>Summons a boss, starts an event or uses a license.</summary>
[Packet((byte)PacketTypes.SpawnBossorInvasion, PacketDirection.ClientToServer)]
public sealed class SpawnBossOrInvasion : PacketBase
{
    public override byte Id => (byte)PacketTypes.SpawnBossorInvasion;

    public short PlayerSlot { get; set; }

    /// <summary>An NPC type, or a negative event or license code.</summary>
    public short SpawnType { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt16(PlayerSlot);
        writer.WriteInt16(SpawnType);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadInt16();
        SpawnType = reader.ReadInt16();
    }
}
