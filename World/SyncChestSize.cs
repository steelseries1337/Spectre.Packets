namespace Spectre.Packets.World;

/// <summary>Changes how many slots a chest has.</summary>
[Packet((byte)PacketTypes.SyncChestSize, PacketDirection.ServerToClient)]
public sealed class SyncChestSize : PacketBase
{
    public override byte Id => (byte)PacketTypes.SyncChestSize;

    public short ChestIndex { get; set; }
    public short NewSize { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt16(ChestIndex);
        writer.WriteInt16(NewSize);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        ChestIndex = reader.ReadInt16();
        NewSize = reader.ReadInt16();
    }
}
