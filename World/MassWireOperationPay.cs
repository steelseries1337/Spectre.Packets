namespace Spectre.Packets.World;

/// <summary>Takes the wire or actuators a mass wiring used from the player's inventory.</summary>
[Packet((byte)PacketTypes.MassWireOperationPay, PacketDirection.ServerToClient)]
public sealed class MassWireOperationPay : PacketBase
{
    public override byte Id => (byte)PacketTypes.MassWireOperationPay;

    public short ItemType { get; set; }
    public short Count { get; set; }
    public byte PlayerSlot { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt16(ItemType);
        writer.WriteInt16(Count);
        writer.WriteByte(PlayerSlot);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        ItemType = reader.ReadInt16();
        Count = reader.ReadInt16();
        PlayerSlot = reader.ReadByte();
    }
}
