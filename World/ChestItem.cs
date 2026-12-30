namespace Spectre.Packets.World;

[Packet((byte)PacketTypes.ChestItem, PacketDirection.Both)]
public sealed class ChestItem : PacketBase
{
    public override byte Id => (byte)PacketTypes.ChestItem;

    public short ChestIndex { get; set; }
    public byte Slot { get; set; }
    public short Stack { get; set; }
    public byte Prefix { get; set; }

    /// <summary>The item type.</summary>
    public short ItemNetId { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt16(ChestIndex);
        writer.WriteByte(Slot);
        writer.WriteInt16(Stack);
        writer.WriteByte(Prefix);
        writer.WriteInt16(ItemNetId);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        ChestIndex = reader.ReadInt16();
        Slot = reader.ReadByte();
        Stack = reader.ReadInt16();
        Prefix = reader.ReadByte();
        ItemNetId = reader.ReadInt16();
    }
}
