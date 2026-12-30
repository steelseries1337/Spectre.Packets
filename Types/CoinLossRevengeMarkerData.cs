using Spectre.Packets.Internal;

namespace Spectre.Packets.Types;

/// <summary>An NPC that keeps coins a player lost, waiting to come back.</summary>
public sealed class CoinLossRevengeMarkerData
{
    public int UniqueId { get; set; }
    public float LocationX { get; set; }
    public float LocationY { get; set; }
    public int NpcNetId { get; set; }
    public float NpcHpPercent { get; set; }
    public int NpcTypeAgainstDiscouragement { get; set; }
    public int NpcAiStyleAgainstDiscouragement { get; set; }
    public int CoinsValue { get; set; }
    public float BaseValue { get; set; }
    public bool SpawnedFromStatue { get; set; }

    public void Serialize(BinaryWriter writer) => BinaryInterop.Write(writer, Serialize);

    public void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt32(UniqueId);
        writer.WriteSingle(LocationX);
        writer.WriteSingle(LocationY);
        writer.WriteInt32(NpcNetId);
        writer.WriteSingle(NpcHpPercent);
        writer.WriteInt32(NpcTypeAgainstDiscouragement);
        writer.WriteInt32(NpcAiStyleAgainstDiscouragement);
        writer.WriteInt32(CoinsValue);
        writer.WriteSingle(BaseValue);
        writer.WriteBoolean(SpawnedFromStatue);
    }

    public void Deserialize(BinaryReader reader) => BinaryInterop.Read(reader, Deserialize);

    public void Deserialize(ref PacketReader reader)
    {
        UniqueId = reader.ReadInt32();
        LocationX = reader.ReadSingle();
        LocationY = reader.ReadSingle();
        NpcNetId = reader.ReadInt32();
        NpcHpPercent = reader.ReadSingle();
        NpcTypeAgainstDiscouragement = reader.ReadInt32();
        NpcAiStyleAgainstDiscouragement = reader.ReadInt32();
        CoinsValue = reader.ReadInt32();
        BaseValue = reader.ReadSingle();
        SpawnedFromStatue = reader.ReadBoolean();
    }

    public void Reset()
    {
        UniqueId = 0;
        LocationX = 0f;
        LocationY = 0f;
        NpcNetId = 0;
        NpcHpPercent = 0f;
        NpcTypeAgainstDiscouragement = 0;
        NpcAiStyleAgainstDiscouragement = 0;
        CoinsValue = 0;
        BaseValue = 0f;
        SpawnedFromStatue = false;
    }
}
