namespace Spectre.Packets.World;

/// <summary>What the travelling merchant sells.</summary>
[Packet((byte)PacketTypes.TravellingMerchantInventory, PacketDirection.ServerToClient)]
public sealed class TravellingMerchantInventory : PacketBase
{
    public override byte Id => (byte)PacketTypes.TravellingMerchantInventory;

    /// <summary>Item types, the client reads 40.</summary>
    public short[] Slots { get; set; } = [];

    public override void Serialize(ref PacketWriter writer)
    {
        foreach (short slot in Slots)
            writer.WriteInt16(slot);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        int remaining = reader.RemainingCount;
        if ((remaining & 1) != 0)
            throw new InvalidDataException("Traveling merchant inventory payload must contain an even number of bytes.");

        int count = remaining / sizeof(short);
        Slots = new short[count];
        for (int i = 0; i < count; i++)
            Slots[i] = reader.ReadInt16();
    }
}
