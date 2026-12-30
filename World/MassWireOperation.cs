namespace Spectre.Packets.World;

/// <summary>Wires or cuts along a path with the Grand Design.</summary>
[Packet((byte)PacketTypes.MassWireOperation, PacketDirection.ClientToServer)]
public sealed class MassWireOperation : PacketBase
{
    public override byte Id => (byte)PacketTypes.MassWireOperation;

    public short StartX { get; set; }
    public short StartY { get; set; }
    public short EndX { get; set; }
    public short EndY { get; set; }

    /// <summary>Bits 0 to 3 red, green, blue and yellow wire, bit 4 actuator, bit 5 cutter.</summary>
    public byte ToolMode { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt16(StartX);
        writer.WriteInt16(StartY);
        writer.WriteInt16(EndX);
        writer.WriteInt16(EndY);
        writer.WriteByte(ToolMode);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        StartX = reader.ReadInt16();
        StartY = reader.ReadInt16();
        EndX = reader.ReadInt16();
        EndY = reader.ReadInt16();
        ToolMode = reader.ReadByte();
    }
}
