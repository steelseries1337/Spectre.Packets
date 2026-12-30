namespace Spectre.Packets.Packets;

/// <summary>The server asks the owner to give an item up, the owner answers with the same packet.</summary>
[Packet((byte)PacketTypes.RemoveItemOwner, PacketDirection.Both)]
public sealed class RemoveItemOwnerPacket : PacketBase
{
    public override byte Id => (byte)PacketTypes.RemoveItemOwner;

    public short ItemIndex { get; set; }

    /// <summary>From a client: the item stays with the server, no new owner is picked. Since protocol 325.</summary>
    public bool ForceAssignToServer { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt16(ItemIndex);
        writer.WriteBoolean(ForceAssignToServer);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        ItemIndex = reader.ReadInt16();
        ForceAssignToServer = reader.ReadBoolean();
    }

    /// <summary>Writes the layout of protocols 315 to 324, the item index alone.</summary>
    public void SerializeLegacy(ref PacketWriter writer) => writer.WriteInt16(ItemIndex);

    /// <summary>Reads the layout of protocols 315 to 324.</summary>
    public void DeserializeLegacy(ref PacketReader reader)
    {
        ItemIndex = reader.ReadInt16();
        ForceAssignToServer = false;
    }

    public override string ToString()
        => $"RemoveItemOwner(ItemIndex={ItemIndex}, ForceAssignToServer={ForceAssignToServer})";
}
