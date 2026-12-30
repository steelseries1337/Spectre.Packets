using Spectre.Packets.Internal;

namespace Spectre.Packets.Types;

public sealed class TileSquareCellData
{
    public bool IsActive { get; set; }
    public ushort TileType { get; set; }
    public short FrameX { get; set; }
    public short FrameY { get; set; }

    public ushort WallType { get; set; }
    public byte LiquidAmount { get; set; }
    public byte LiquidType { get; set; }

    public bool Wire { get; set; }
    public bool HalfBrick { get; set; }
    public bool Actuator { get; set; }
    public bool InActive { get; set; }
    public bool Wire2 { get; set; }
    public bool Wire3 { get; set; }
    public bool Wire4 { get; set; }

    public byte TileColor { get; set; }
    public byte WallColor { get; set; }
    public byte Slope { get; set; }

    public bool FullbrightBlock { get; set; }
    public bool FullbrightWall { get; set; }
    public bool InvisibleBlock { get; set; }
    public bool InvisibleWall { get; set; }

    public void Serialize(BinaryWriter writer) => BinaryInterop.Write(writer, Serialize);

    public void Serialize(ref PacketWriter writer)
    {
        BitsByte flags1 = 0;
        BitsByte flags2 = 0;
        BitsByte flags3 = 0;

        flags1[0] = IsActive;
        flags1[2] = WallType > 0;
        flags1[3] = LiquidAmount > 0;
        flags1[4] = Wire;
        flags1[5] = HalfBrick;
        flags1[6] = Actuator;
        flags1[7] = InActive;

        flags2[0] = Wire2;
        flags2[1] = Wire3;
        flags2[2] = IsActive && TileColor > 0;
        flags2[3] = WallType > 0 && WallColor > 0;
        flags2 = (byte)(flags2 | (Slope & 0b111) << 4);
        flags2[7] = Wire4;

        flags3[0] = FullbrightBlock;
        flags3[1] = FullbrightWall;
        flags3[2] = InvisibleBlock;
        flags3[3] = InvisibleWall;

        flags1.Write(ref writer);
        flags2.Write(ref writer);
        flags3.Write(ref writer);

        if (flags2[2])
            writer.WriteByte(TileColor);

        if (flags2[3])
            writer.WriteByte(WallColor);

        if (IsActive)
        {
            writer.WriteUInt16(TileType);
            if (TileProtocolTables.NeedsFrameData(TileType))
            {
                writer.WriteInt16(FrameX);
                writer.WriteInt16(FrameY);
            }
        }

        if (WallType > 0)
            writer.WriteUInt16(WallType);

        if (LiquidAmount > 0)
        {
            writer.WriteByte(LiquidAmount);
            writer.WriteByte(LiquidType);
        }
    }

    public void Deserialize(BinaryReader reader) => BinaryInterop.Read(reader, Deserialize);

    public void Deserialize(ref PacketReader reader)
    {
        BitsByte flags1 = BitsByte.Read(ref reader);
        BitsByte flags2 = BitsByte.Read(ref reader);
        BitsByte flags3 = BitsByte.Read(ref reader);

        IsActive = flags1[0];
        Wire = flags1[4];
        HalfBrick = flags1[5];
        Actuator = flags1[6];
        InActive = flags1[7];

        Wire2 = flags2[0];
        Wire3 = flags2[1];
        Wire4 = flags2[7];
        Slope = (byte)(((byte)flags2 >> 4) & 0b111);

        FullbrightBlock = flags3[0];
        FullbrightWall = flags3[1];
        InvisibleBlock = flags3[2];
        InvisibleWall = flags3[3];

        TileColor = flags2[2] ? reader.ReadByte() : (byte)0;
        WallColor = flags2[3] ? reader.ReadByte() : (byte)0;

        if (IsActive)
        {
            TileType = reader.ReadUInt16();
            if (TileProtocolTables.NeedsFrameData(TileType))
            {
                FrameX = reader.ReadInt16();
                FrameY = reader.ReadInt16();
            }
            else
            {
                FrameX = -1;
                FrameY = -1;
            }
        }
        else
        {
            TileType = 0;
            FrameX = 0;
            FrameY = 0;
        }

        WallType = flags1[2] ? reader.ReadUInt16() : (ushort)0;
        if (flags1[3])
        {
            LiquidAmount = reader.ReadByte();
            LiquidType = reader.ReadByte();
        }
        else
        {
            LiquidAmount = 0;
            LiquidType = 0;
        }
    }

    public void Reset()
    {
        IsActive = false;
        TileType = 0;
        FrameX = 0;
        FrameY = 0;
        WallType = 0;
        LiquidAmount = 0;
        LiquidType = 0;
        Wire = false;
        HalfBrick = false;
        Actuator = false;
        InActive = false;
        Wire2 = false;
        Wire3 = false;
        Wire4 = false;
        TileColor = 0;
        WallColor = 0;
        Slope = 0;
        FullbrightBlock = false;
        FullbrightWall = false;
        InvisibleBlock = false;
        InvisibleWall = false;
    }
}
