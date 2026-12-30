namespace Spectre.Packets.World;

/// <summary>Removes a marker of lost coins.</summary>
[Packet((byte)PacketTypes.RemoveRevengeMarker, PacketDirection.ServerToClient)]
public sealed class RemoveRevengeMarker : PacketBase
{
    public override byte Id => (byte)PacketTypes.RemoveRevengeMarker;

    public int MarkerUniqueId { get; set; }

    public override void Serialize(ref PacketWriter writer) => writer.WriteInt32(MarkerUniqueId);

    public override void Deserialize(ref PacketReader reader) => MarkerUniqueId = reader.ReadInt32();
}
