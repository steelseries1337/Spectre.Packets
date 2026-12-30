namespace Spectre.Packets.Modules;

/// <summary>A pylon appeared or disappeared, or a player asks to travel to one.</summary>
public sealed class NetTeleportPylonModulePayload : NetModulePayloadBase
{
    public override ushort ModuleId => (ushort)NetModuleIds.TeleportPylon;

    public TeleportPylonSubPacketType SubType { get; set; }
    public short TileX { get; set; }
    public short TileY { get; set; }

    /// <summary>
    /// 0 forest, 1 jungle, 2 hallow, 3 cavern, 4 ocean, 5 desert, 6 snow, 7 mushroom, 8 universal,
    /// 9 underworld, 10 shimmer.
    /// </summary>
    public byte PylonType { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte((byte)SubType);
        writer.WriteInt16(TileX);
        writer.WriteInt16(TileY);
        writer.WriteByte(PylonType);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        SubType = (TeleportPylonSubPacketType)reader.ReadByte();
        TileX = reader.ReadInt16();
        TileY = reader.ReadInt16();
        PylonType = reader.ReadByte();
    }

    public override string ToString()
        => $"TeleportPylon(SubType={SubType}, X={TileX}, Y={TileY}, PylonType={PylonType})";
}
