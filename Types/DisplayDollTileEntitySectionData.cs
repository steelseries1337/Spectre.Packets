using Spectre.Packets.Internal;

namespace Spectre.Packets.Types;

public sealed class DisplayDollTileEntitySectionData : TileEntitySectionData
{
    public override TileEntityNetworkType Type => TileEntityNetworkType.DisplayDoll;

    public byte Pose { get; set; }
    public TileEntityItemData[] Equipment { get; } = TileEntityItems.Create(9);
    public TileEntityItemData[] Dyes { get; } = TileEntityItems.Create(9);
    public TileEntityItemData[] Misc { get; } = TileEntityItems.Create(1);

    protected override void SerializeExtra(ref PacketWriter writer)
        => TileEntityItems.WriteDisplayDoll(ref writer, Pose, Equipment, Dyes, Misc);

    protected override void DeserializeExtra(ref PacketReader reader)
        => Pose = TileEntityItems.ReadDisplayDoll(ref reader, Equipment, Dyes, Misc);
}
