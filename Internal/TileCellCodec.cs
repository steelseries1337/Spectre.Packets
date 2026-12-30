using System.Buffers.Binary;
using Spectre.Packets.Types;

namespace Spectre.Packets.Internal;

/// <summary>One tile of packet 10: up to four chained header bytes, the fields they announce, then the run length.</summary>
internal static class TileCellCodec
{
    private const int MaxHeaders = 4;
    private const int MaxCellSize = 20;

    public static void Write(ref PacketWriter writer, in TileSectionCellData cell, int runLength)
    {
        byte header1 = 0;
        byte header2 = 0;
        byte header3 = 0;
        byte header4 = 0;
        Span<byte> buffer = stackalloc byte[MaxCellSize];
        int length = MaxHeaders;

        if (cell.IsActive)
        {
            header1 |= 0x02;
            buffer[length++] = (byte)cell.TileType;
            if (cell.TileType > byte.MaxValue)
            {
                header1 |= 0x20;
                buffer[length++] = (byte)(cell.TileType >> 8);
            }

            if (TileProtocolTables.NeedsFrameData(cell.TileType))
            {
                BinaryPrimitives.WriteInt16LittleEndian(buffer[length..], cell.FrameX);
                BinaryPrimitives.WriteInt16LittleEndian(buffer[(length + 2)..], cell.FrameY);
                length += 4;
            }

            if (cell.TileColor != 0)
            {
                header3 |= 0x08;
                buffer[length++] = cell.TileColor;
            }
        }

        if (cell.WallType != 0)
        {
            header1 |= 0x04;
            buffer[length++] = (byte)cell.WallType;

            if (cell.WallColor != 0)
            {
                header3 |= 0x10;
                buffer[length++] = cell.WallColor;
            }
        }

        if (cell.LiquidAmount != 0)
        {
            header1 |= cell.LiquidType switch
            {
                TileSectionLiquidType.Lava => (byte)0x10,
                TileSectionLiquidType.Honey => (byte)0x18,
                _ => (byte)0x08
            };

            if (cell.LiquidType == TileSectionLiquidType.Shimmer)
                header3 |= 0x80;

            buffer[length++] = cell.LiquidAmount;
        }

        if (cell.Wire)
            header2 |= 0x02;
        if (cell.Wire2)
            header2 |= 0x04;
        if (cell.Wire3)
            header2 |= 0x08;
        if (cell.HalfBrick)
            header2 |= 0x10;
        else if (cell.Slope != 0)
            header2 |= (byte)((cell.Slope + 1) << 4);

        if (cell.Actuator)
            header3 |= 0x02;
        if (cell.InActive)
            header3 |= 0x04;
        if (cell.Wire4)
            header3 |= 0x20;
        if (cell.WallType > byte.MaxValue)
        {
            header3 |= 0x40;
            buffer[length++] = (byte)(cell.WallType >> 8);
        }

        if (cell.InvisibleBlock)
            header4 |= 0x02;
        if (cell.InvisibleWall)
            header4 |= 0x04;
        if (cell.FullbrightBlock)
            header4 |= 0x08;
        if (cell.FullbrightWall)
            header4 |= 0x10;

        if (header4 != 0)
            header3 |= 0x01;
        if (header3 != 0)
            header2 |= 0x01;
        if (header2 != 0)
            header1 |= 0x01;

        if (runLength > byte.MaxValue)
        {
            header1 |= 0x80;
            BinaryPrimitives.WriteInt16LittleEndian(buffer[length..], checked((short)runLength));
            length += 2;
        }
        else if (runLength > 0)
        {
            header1 |= 0x40;
            buffer[length++] = (byte)runLength;
        }

        int start = MaxHeaders;
        if (header4 != 0)
            buffer[--start] = header4;
        if (header3 != 0)
            buffer[--start] = header3;
        if (header2 != 0)
            buffer[--start] = header2;
        buffer[--start] = header1;

        writer.WriteBytes(buffer[start..length]);
    }

    public static TileSectionCellData Read(ref PacketReader reader, out int runLength)
    {
        TileSectionCellData cell = default;

        byte header1 = reader.ReadByte();
        byte header2 = (header1 & 0x01) != 0 ? reader.ReadByte() : (byte)0;
        byte header3 = (header2 & 0x01) != 0 ? reader.ReadByte() : (byte)0;
        byte header4 = (header3 & 0x01) != 0 ? reader.ReadByte() : (byte)0;

        if ((header1 & 0x02) != 0)
        {
            cell.IsActive = true;
            cell.TileType = (header1 & 0x20) != 0 ? reader.ReadUInt16() : reader.ReadByte();

            if (TileProtocolTables.NeedsFrameData(cell.TileType))
            {
                cell.FrameX = reader.ReadInt16();
                cell.FrameY = reader.ReadInt16();
            }
            else
            {
                cell.FrameX = -1;
                cell.FrameY = -1;
            }

            if ((header3 & 0x08) != 0)
                cell.TileColor = reader.ReadByte();
        }

        if ((header1 & 0x04) != 0)
        {
            cell.WallType = reader.ReadByte();
            if ((header3 & 0x10) != 0)
                cell.WallColor = reader.ReadByte();
        }

        int liquid = (header1 & 0x18) >> 3;
        if (liquid != 0)
        {
            cell.LiquidAmount = reader.ReadByte();
            cell.LiquidType = (header3 & 0x80) != 0
                ? TileSectionLiquidType.Shimmer
                : (TileSectionLiquidType)liquid;
        }

        cell.Wire = (header2 & 0x02) != 0;
        cell.Wire2 = (header2 & 0x04) != 0;
        cell.Wire3 = (header2 & 0x08) != 0;

        int shape = (header2 & 0x70) >> 4;
        cell.HalfBrick = shape == 1;
        cell.Slope = (byte)Math.Max(shape - 1, 0);

        cell.Actuator = (header3 & 0x02) != 0;
        cell.InActive = (header3 & 0x04) != 0;
        cell.Wire4 = (header3 & 0x20) != 0;
        if ((header3 & 0x40) != 0)
            cell.WallType |= (ushort)(reader.ReadByte() << 8);

        cell.InvisibleBlock = (header4 & 0x02) != 0;
        cell.InvisibleWall = (header4 & 0x04) != 0;
        cell.FullbrightBlock = (header4 & 0x08) != 0;
        cell.FullbrightWall = (header4 & 0x10) != 0;

        runLength = (header1 & 0xC0) switch
        {
            0x00 => 0,
            0x40 => reader.ReadByte(),
            _ => reader.ReadInt16(),
        };

        return cell;
    }
}
