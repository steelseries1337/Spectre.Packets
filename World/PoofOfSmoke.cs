namespace Spectre.Packets.World;

/// <summary>A puff of smoke.</summary>
[Packet((byte)PacketTypes.PoofOfSmoke, PacketDirection.ServerToClient)]
public sealed class PoofOfSmoke : PacketBase
{
    public override byte Id => (byte)PacketTypes.PoofOfSmoke;

    /// <summary>Position in pixels, packed as two half floats.</summary>
    public uint PackedPosition { get; set; }

    public override void Serialize(ref PacketWriter writer) => writer.WriteUInt32(PackedPosition);

    public override void Deserialize(ref PacketReader reader) => PackedPosition = reader.ReadUInt32();
}
