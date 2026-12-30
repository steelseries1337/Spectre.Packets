using Spectre.Packets.Types;

namespace Spectre.Packets.Internal;

internal static class TileEntityItems
{
    public static TileEntityItemData[] Create(int length)
    {
        var items = new TileEntityItemData[length];
        for (int i = 0; i < items.Length; i++)
            items[i] = new TileEntityItemData();

        return items;
    }

    public static void Reset(TileEntityItemData[] items)
    {
        foreach (TileEntityItemData item in items)
            item.Reset();
    }

    public static void WriteHatRack(ref PacketWriter writer, TileEntityItemData[] items, TileEntityItemData[] dyes)
    {
        writer.WriteByte((byte)(PresenceMask(items) | PresenceMask(dyes) << 2));
        WritePresent(ref writer, items);
        WritePresent(ref writer, dyes);
    }

    public static void ReadHatRack(ref PacketReader reader, TileEntityItemData[] items, TileEntityItemData[] dyes)
    {
        int mask = reader.ReadByte();
        ReadPresent(ref reader, items, mask);
        ReadPresent(ref reader, dyes, mask >> 2);
    }

    public static void WriteDisplayDoll(
        ref PacketWriter writer,
        byte pose,
        TileEntityItemData[] equipment,
        TileEntityItemData[] dyes,
        TileEntityItemData[] misc)
    {
        int equipmentMask = PresenceMask(equipment);
        int dyeMask = PresenceMask(dyes);

        BitsByte extra = 0;
        extra[0] = !misc[0].IsAir;
        extra[1] = !equipment[8].IsAir;
        extra[2] = !dyes[8].IsAir;

        writer.WriteByte((byte)equipmentMask);
        writer.WriteByte((byte)dyeMask);
        writer.WriteByte(pose);
        writer.WriteByte(extra);

        WritePresent(ref writer, equipment);
        WritePresent(ref writer, dyes);
        WritePresent(ref writer, misc);
    }

    public static byte ReadDisplayDoll(
        ref PacketReader reader,
        TileEntityItemData[] equipment,
        TileEntityItemData[] dyes,
        TileEntityItemData[] misc)
    {
        int equipmentMask = reader.ReadByte();
        int dyeMask = reader.ReadByte();
        byte pose = reader.ReadByte();
        BitsByte extra = BitsByte.Read(ref reader);

        ReadPresent(ref reader, equipment, equipmentMask | (extra[1] ? 1 << 8 : 0));
        ReadPresent(ref reader, dyes, dyeMask | (extra[2] ? 1 << 8 : 0));
        ReadPresent(ref reader, misc, extra);
        return pose;
    }

    private static int PresenceMask(TileEntityItemData[] items)
    {
        int mask = 0;
        for (int i = 0; i < items.Length; i++)
        {
            if (!items[i].IsAir)
                mask |= 1 << i;
        }

        return mask;
    }

    private static void WritePresent(ref PacketWriter writer, TileEntityItemData[] items)
    {
        foreach (TileEntityItemData item in items)
        {
            if (!item.IsAir)
                item.Serialize(ref writer);
        }
    }

    private static void ReadPresent(ref PacketReader reader, TileEntityItemData[] items, int mask)
    {
        for (int i = 0; i < items.Length; i++)
        {
            items[i].Reset();
            if ((mask & (1 << i)) != 0)
                items[i].Deserialize(ref reader);
        }
    }
}
