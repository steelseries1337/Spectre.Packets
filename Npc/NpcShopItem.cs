using Spectre.Packets.Types;

namespace Spectre.Packets.Npc;

/// <summary>Replaces one slot of the NPC shop the client has open.</summary>
[Packet((byte)PacketTypes.NpcShopItem, PacketDirection.ServerToClient)]
public sealed class NpcShopItem : PacketBase
{
    public override byte Id => (byte)PacketTypes.NpcShopItem;

    public byte Slot { get; set; }
    public short ItemType { get; set; }
    public short Stack { get; set; }
    public byte Prefix { get; set; }

    /// <summary>Price in copper coins.</summary>
    public int Value { get; set; }
    public BitsByte Flags { get; set; }

    public bool BuyOnce
    {
        get => Flags[0];
        set => Flags = Flags.With(0, value);
    }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(Slot);
        writer.WriteInt16(ItemType);
        writer.WriteInt16(Stack);
        writer.WriteByte(Prefix);
        writer.WriteInt32(Value);
        Flags.Write(ref writer);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        Slot = reader.ReadByte();
        ItemType = reader.ReadInt16();
        Stack = reader.ReadInt16();
        Prefix = reader.ReadByte();
        Value = reader.ReadInt32();
        Flags = BitsByte.Read(ref reader);
    }
}
