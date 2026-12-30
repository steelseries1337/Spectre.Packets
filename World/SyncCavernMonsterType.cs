namespace Spectre.Packets.World;

/// <summary>NPC types of the cavern monsters of this world, two groups of three.</summary>
[Packet((byte)PacketTypes.SyncCavernMonsterType, PacketDirection.ServerToClient)]
public sealed class SyncCavernMonsterType : PacketBase
{
    public override byte Id => (byte)PacketTypes.SyncCavernMonsterType;

    private const int Count = 6;

    public ushort[] MonsterTypes { get; set; } = new ushort[Count];

    public override void Serialize(ref PacketWriter writer)
    {
        for (int i = 0; i < Count; i++)
            writer.WriteUInt16(MonsterTypes[i]);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        MonsterTypes = new ushort[Count];
        for (int i = 0; i < Count; i++)
            MonsterTypes[i] = reader.ReadUInt16();
    }
}
