using Spectre.Packets.Internal;

namespace Spectre.Packets.Types;

public sealed class HatRackTileEntitySectionData : TileEntitySectionData
{
    public override TileEntityNetworkType Type => TileEntityNetworkType.HatRack;

    public TileEntityItemData[] Items { get; } = TileEntityItems.Create(2);
    public TileEntityItemData[] Dyes { get; } = TileEntityItems.Create(2);

    protected override void SerializeExtra(ref PacketWriter writer)
        => TileEntityItems.WriteHatRack(ref writer, Items, Dyes);

    protected override void DeserializeExtra(ref PacketReader reader)
        => TileEntityItems.ReadHatRack(ref reader, Items, Dyes);
}
