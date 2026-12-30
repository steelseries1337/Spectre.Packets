namespace Spectre.Packets.Modules;

/// <summary>Liquid of changed tiles.</summary>
public sealed class NetLiquidModulePayload : NetModulePayloadBase
{
    public override ushort ModuleId => (ushort)NetModuleIds.Liquid;

    public List<NetLiquidChangeData> Changes { get; } = [];

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteUInt16(checked((ushort)Changes.Count));
        for (int i = 0; i < Changes.Count; i++)
            Changes[i].Serialize(ref writer);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        Changes.Clear();
        int count = reader.ReadUInt16();
        Changes.EnsureCapacity(count);
        for (int i = 0; i < count; i++)
        {
            NetLiquidChangeData change = default;
            change.Deserialize(ref reader);
            Changes.Add(change);
        }
    }

    public override string ToString() => $"Liquid(Changes={Changes.Count})";
}
