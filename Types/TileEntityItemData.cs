using Spectre.Packets.Internal;

namespace Spectre.Packets.Types;

public sealed class TileEntityItemData
{
    public short ItemType { get; set; }
    public byte Prefix { get; set; }
    public short Stack { get; set; }

    public bool IsAir => ItemType == 0;

    public void Serialize(BinaryWriter writer) => BinaryInterop.Write(writer, Serialize);

    public void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt16(ItemType);
        writer.WriteByte(Prefix);
        writer.WriteInt16(Stack);
    }

    public void Deserialize(BinaryReader reader) => BinaryInterop.Read(reader, Deserialize);

    public void Deserialize(ref PacketReader reader)
    {
        ItemType = reader.ReadInt16();
        Prefix = reader.ReadByte();
        Stack = reader.ReadInt16();
    }

    /// <summary>The layout of packets 121 and 124, which put the stack before the prefix.</summary>
    internal void SerializeStackFirst(ref PacketWriter writer)
    {
        writer.WriteInt16(ItemType);
        writer.WriteInt16(Stack);
        writer.WriteByte(Prefix);
    }

    internal void DeserializeStackFirst(ref PacketReader reader)
    {
        ItemType = reader.ReadInt16();
        Stack = reader.ReadInt16();
        Prefix = reader.ReadByte();
    }

    public void Reset()
    {
        ItemType = 0;
        Prefix = 0;
        Stack = 0;
    }
}
