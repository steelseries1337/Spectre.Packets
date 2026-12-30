namespace Spectre.Packets.Types;

/// <summary>One tile of a tile section. A struct, so a section keeps its cells in one array.</summary>
public struct TileSectionCellData : IEquatable<TileSectionCellData>
{
    private const ushort IsActiveFlag = 1 << 0;
    private const ushort WireFlag = 1 << 1;
    private const ushort Wire2Flag = 1 << 2;
    private const ushort Wire3Flag = 1 << 3;
    private const ushort Wire4Flag = 1 << 4;
    private const ushort HalfBrickFlag = 1 << 5;
    private const ushort ActuatorFlag = 1 << 6;
    private const ushort InActiveFlag = 1 << 7;
    private const ushort InvisibleBlockFlag = 1 << 8;
    private const ushort InvisibleWallFlag = 1 << 9;
    private const ushort FullbrightBlockFlag = 1 << 10;
    private const ushort FullbrightWallFlag = 1 << 11;

    private ushort _flags;

    public bool IsActive
    {
        readonly get => (_flags & IsActiveFlag) != 0;
        set => SetFlag(IsActiveFlag, value);
    }

    public ushort TileType { get; set; }
    public short FrameX { get; set; }
    public short FrameY { get; set; }
    public ushort WallType { get; set; }
    public byte LiquidAmount { get; set; }
    public TileSectionLiquidType LiquidType { get; set; }

    public bool Wire
    {
        readonly get => (_flags & WireFlag) != 0;
        set => SetFlag(WireFlag, value);
    }

    public bool Wire2
    {
        readonly get => (_flags & Wire2Flag) != 0;
        set => SetFlag(Wire2Flag, value);
    }

    public bool Wire3
    {
        readonly get => (_flags & Wire3Flag) != 0;
        set => SetFlag(Wire3Flag, value);
    }

    public bool Wire4
    {
        readonly get => (_flags & Wire4Flag) != 0;
        set => SetFlag(Wire4Flag, value);
    }

    public bool HalfBrick
    {
        readonly get => (_flags & HalfBrickFlag) != 0;
        set => SetFlag(HalfBrickFlag, value);
    }

    public byte Slope { get; set; }

    public bool Actuator
    {
        readonly get => (_flags & ActuatorFlag) != 0;
        set => SetFlag(ActuatorFlag, value);
    }

    public bool InActive
    {
        readonly get => (_flags & InActiveFlag) != 0;
        set => SetFlag(InActiveFlag, value);
    }

    public byte TileColor { get; set; }
    public byte WallColor { get; set; }

    public bool InvisibleBlock
    {
        readonly get => (_flags & InvisibleBlockFlag) != 0;
        set => SetFlag(InvisibleBlockFlag, value);
    }

    public bool InvisibleWall
    {
        readonly get => (_flags & InvisibleWallFlag) != 0;
        set => SetFlag(InvisibleWallFlag, value);
    }

    public bool FullbrightBlock
    {
        readonly get => (_flags & FullbrightBlockFlag) != 0;
        set => SetFlag(FullbrightBlockFlag, value);
    }

    public bool FullbrightWall
    {
        readonly get => (_flags & FullbrightWallFlag) != 0;
        set => SetFlag(FullbrightWallFlag, value);
    }

    private void SetFlag(ushort flag, bool value)
    {
        if (value)
            _flags |= flag;
        else
            _flags = (ushort)(_flags & ~flag);
    }

    public readonly bool Equals(TileSectionCellData other)
    {
        return _flags == other._flags
            && TileType == other.TileType
            && FrameX == other.FrameX
            && FrameY == other.FrameY
            && WallType == other.WallType
            && LiquidAmount == other.LiquidAmount
            && LiquidType == other.LiquidType
            && Slope == other.Slope
            && TileColor == other.TileColor
            && WallColor == other.WallColor;
    }

    public override readonly bool Equals(object? obj) => obj is TileSectionCellData other && Equals(other);

    public override readonly int GetHashCode()
    {
        HashCode hash = new();
        hash.Add(_flags);
        hash.Add(TileType);
        hash.Add(FrameX);
        hash.Add(FrameY);
        hash.Add(WallType);
        hash.Add(LiquidAmount);
        hash.Add((int)LiquidType);
        hash.Add(Slope);
        hash.Add(TileColor);
        hash.Add(WallColor);
        return hash.ToHashCode();
    }

    public static bool operator ==(TileSectionCellData left, TileSectionCellData right) => left.Equals(right);

    public static bool operator !=(TileSectionCellData left, TileSectionCellData right) => !left.Equals(right);
}
