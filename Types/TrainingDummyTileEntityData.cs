namespace Spectre.Packets.Types;

public sealed class TrainingDummyTileEntityData : TileEntityNetworkData
{
    public override TileEntityNetworkType Type => TileEntityNetworkType.TrainingDummy;

    public short NpcIndex { get; set; } = -1;

    protected override void SerializeExtra(ref PacketWriter writer) => writer.WriteInt16(NpcIndex);

    protected override void DeserializeExtra(ref PacketReader reader) => NpcIndex = reader.ReadInt16();

    public override void Reset()
    {
        base.Reset();
        NpcIndex = -1;
    }
}
