using Spectre.Packets.Types;

namespace Spectre.Packets.World;

/// <summary>Adds a marker of lost coins.</summary>
[Packet((byte)PacketTypes.SyncRevengeMarker, PacketDirection.ServerToClient)]
public sealed class SyncRevengeMarker : PacketBase
{
    public override byte Id => (byte)PacketTypes.SyncRevengeMarker;

    public CoinLossRevengeMarkerData Marker { get; } = new();

    public override void Serialize(ref PacketWriter writer) => Marker.Serialize(ref writer);

    public override void Deserialize(ref PacketReader reader) => Marker.Deserialize(ref reader);

    public override void Reset() => Marker.Reset();
}
