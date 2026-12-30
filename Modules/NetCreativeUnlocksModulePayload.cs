namespace Spectre.Packets.Modules;

/// <summary>Sets how many of an item the client has researched. The game reads it but never sends it.</summary>
public sealed class NetCreativeUnlocksModulePayload : NetModulePayloadBase
{
    internal const int Size = 4;

    public override ushort ModuleId => (ushort)NetModuleIds.CreativeUnlocks;

    public short ItemId { get; set; }

    /// <summary>The new total, not an amount to add.</summary>
    public ushort SacrificeCount { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt16(ItemId);
        writer.WriteUInt16(SacrificeCount);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        ItemId = reader.ReadInt16();
        SacrificeCount = reader.ReadUInt16();
    }

    public override string ToString() => $"CreativeUnlocks(Item={ItemId}, Count={SacrificeCount})";
}
