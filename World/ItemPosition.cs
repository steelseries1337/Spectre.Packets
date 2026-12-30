namespace Spectre.Packets.World;

/// <summary>Moves an item in the world, position in pixels.</summary>
[Packet((byte)PacketTypes.ItemPosition, PacketDirection.ServerToClient)]
public sealed class ItemPosition : PacketBase
{
    public override byte Id => (byte)PacketTypes.ItemPosition;

    public short ItemIndex { get; set; }
    public float X { get; set; }
    public float Y { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt16(ItemIndex);
        writer.WriteSingle(X);
        writer.WriteSingle(Y);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        ItemIndex = reader.ReadInt16();
        X = reader.ReadSingle();
        Y = reader.ReadSingle();
    }
}
