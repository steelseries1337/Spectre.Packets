namespace Spectre.Packets.Modules;

/// <summary>A player researched items, teammates get the progress too.</summary>
public sealed class NetCreativeUnlocksPlayerReportModulePayload : NetModulePayloadBase
{
    public override ushort ModuleId => (ushort)NetModuleIds.CreativeUnlocksPlayerReport;

    /// <summary>The server replaces it with the sender's slot.</summary>
    public byte UserId { get; set; }
    public ushort ItemId { get; set; }
    public ushort Amount { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(UserId);
        writer.WriteUInt16(ItemId);
        writer.WriteUInt16(Amount);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        UserId = reader.ReadByte();
        ItemId = reader.ReadUInt16();
        Amount = reader.ReadUInt16();
    }

    public override string ToString()
        => $"CreativeUnlocks(User={UserId}, ItemId={ItemId}, Amount={Amount})";
}
