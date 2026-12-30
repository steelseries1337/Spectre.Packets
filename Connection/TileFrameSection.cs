namespace Spectre.Packets.Connection;

/// <summary>
/// Makes the client reframe a block of sections. All four values count sections, not tiles.
/// The game no longer sends it.
/// </summary>
[Packet((byte)PacketTypes.TileFrameSection, PacketDirection.ServerToClient)]
public sealed class TileFrameSection : PacketBase
{
    public override byte Id => (byte)PacketTypes.TileFrameSection;

    /// <summary>First section column.</summary>
    public short StartX { get; set; }

    /// <summary>First section row.</summary>
    public short StartY { get; set; }

    /// <summary>Last section column, included, despite the name.</summary>
    public short Width { get; set; }

    /// <summary>Last section row, included, despite the name.</summary>
    public short Height { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt16(StartX);
        writer.WriteInt16(StartY);
        writer.WriteInt16(Width);
        writer.WriteInt16(Height);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        StartX = reader.ReadInt16();
        StartY = reader.ReadInt16();
        Width = reader.ReadInt16();
        Height = reader.ReadInt16();
    }
}
