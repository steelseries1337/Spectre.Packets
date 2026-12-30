namespace Spectre.Packets.Types;

public sealed class LogicSensorTileEntitySectionData : TileEntitySectionData
{
    public override TileEntityNetworkType Type => TileEntityNetworkType.LogicSensor;

    public byte LogicCheck { get; set; }
    public bool On { get; set; }

    protected override void SerializeExtra(ref PacketWriter writer)
    {
        writer.WriteByte(LogicCheck);
        writer.WriteBoolean(On);
    }

    protected override void DeserializeExtra(ref PacketReader reader)
    {
        LogicCheck = reader.ReadByte();
        On = reader.ReadBoolean();
    }
}
