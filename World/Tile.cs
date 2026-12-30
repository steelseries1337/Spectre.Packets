using Spectre.Packets.Types;

namespace Spectre.Packets.World;

/// <summary>One change to a tile, wall or wire. <see cref="Action"/> decides what the other fields mean.</summary>
[Packet((byte)PacketTypes.Tile, PacketDirection.Both)]
public sealed class Tile : PacketBase
{
    public override byte Id => (byte)PacketTypes.Tile;

    public TileManipulationAction Action { get; set; }
    public short TileX { get; set; }
    public short TileY { get; set; }

    /// <summary>
    /// Tile or wall type when placing or replacing, slope for the slope actions.
    /// When removing, 1 is a hit that does not break.
    /// </summary>
    public short Value { get; set; }

    /// <summary>Place style, only for placing or replacing a tile.</summary>
    public byte Style { get; set; }

    public bool FailFlag
    {
        get => Value == 1;
        set => Value = (short)(value ? 1 : 0);
    }

    public ushort TileType
    {
        get => unchecked((ushort)Value);
        set => Value = unchecked((short)value);
    }

    public ushort WallType
    {
        get => unchecked((ushort)Value);
        set => Value = unchecked((short)value);
    }

    public byte Slope
    {
        get => unchecked((byte)Value);
        set => Value = value;
    }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte((byte)Action);
        writer.WriteInt16(TileX);
        writer.WriteInt16(TileY);
        writer.WriteInt16(Value);
        writer.WriteByte(Style);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        Action = (TileManipulationAction)reader.ReadByte();
        TileX = reader.ReadInt16();
        TileY = reader.ReadInt16();
        Value = reader.ReadInt16();
        Style = reader.ReadByte();
    }

    public override void Reset()
    {
        Action = default;
        TileX = 0;
        TileY = 0;
        Value = 0;
        Style = 0;
    }
}
