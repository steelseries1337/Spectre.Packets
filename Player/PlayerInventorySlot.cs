using Spectre.Packets.Types;

namespace Spectre.Packets.Player;

/// <summary>The content of one player slot. The server stores the sender's and passes on the slots others may see.</summary>
[Packet((byte)PacketTypes.PlayerSlot, PacketDirection.Both)]
public sealed class PlayerInventorySlot : PacketBase
{
    public override byte Id => (byte)PacketTypes.PlayerSlot;

    public byte PlayerSlot { get; set; }

    /// <summary>A <see cref="Types.PlayerItemSlotID"/> number.</summary>
    public short SlotIndex { get; set; }
    public short Stack { get; set; }
    public byte Prefix { get; set; }

    /// <summary>The item type, 0 empties the slot.</summary>
    public short ItemNetId { get; set; }
    public bool Favorited { get; set; }

    /// <summary>Makes the client that owns the slot show it as blocked.</summary>
    public bool Blocked { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        writer.WriteInt16(SlotIndex);
        writer.WriteInt16(Stack);
        writer.WriteByte(Prefix);
        writer.WriteInt16(ItemNetId);

        BitsByte flags = 0;
        flags[0] = Favorited;
        flags[1] = Blocked;
        flags.Write(ref writer);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        SlotIndex = reader.ReadInt16();
        Stack = reader.ReadInt16();
        Prefix = reader.ReadByte();
        ItemNetId = reader.ReadInt16();

        BitsByte flags = BitsByte.Read(ref reader);
        Favorited = flags[0];
        Blocked = flags[1];
    }
}
