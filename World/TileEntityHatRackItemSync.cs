using Spectre.Packets.Types;

namespace Spectre.Packets.World;

/// <summary>One slot of a hat rack.</summary>
[Packet((byte)PacketTypes.TileEntityHatRackItemSync, PacketDirection.Both)]
public sealed class TileEntityHatRackItemSync : PacketBase
{
    public override byte Id => (byte)PacketTypes.TileEntityHatRackItemSync;

    public byte PlayerSlot { get; set; }
    public int TileEntityId { get; set; }
    public byte ItemIndex { get; set; }

    /// <summary>On the wire it adds 2 to <see cref="ItemIndex"/>.</summary>
    public bool IsDyeSlot { get; set; }
    public TileEntityItemData Item { get; } = new();

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        writer.WriteInt32(TileEntityId);
        writer.WriteByte(EncodeSlotIndex());
        Item.SerializeStackFirst(ref writer);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        TileEntityId = reader.ReadInt32();
        DecodeSlotIndex(reader.ReadByte());
        Item.DeserializeStackFirst(ref reader);
    }

    public override void Reset()
    {
        PlayerSlot = 0;
        TileEntityId = 0;
        ItemIndex = 0;
        IsDyeSlot = false;
        Item.Reset();
    }

    private byte EncodeSlotIndex()
    {
        if (ItemIndex >= 2)
            throw new InvalidDataException($"Hat rack slot index must be 0 or 1, got {ItemIndex}.");

        return (byte)(ItemIndex + (IsDyeSlot ? 2 : 0));
    }

    private void DecodeSlotIndex(byte encoded)
    {
        IsDyeSlot = encoded >= 2;
        ItemIndex = IsDyeSlot ? (byte)(encoded - 2) : encoded;
    }
}
