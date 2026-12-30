using Spectre.Packets.Types;

namespace Spectre.Packets.World;

/// <summary>A tile entity as the server has it now, or its removal.</summary>
[Packet((byte)PacketTypes.UpdateTileEntity, PacketDirection.ServerToClient)]
public sealed class UpdateTileEntity : PacketBase
{
    public override byte Id => (byte)PacketTypes.UpdateTileEntity;

    public int TileEntityId { get; set; }

    /// <summary>False removes the entity, and <see cref="Entity"/> is not sent.</summary>
    public bool Exists { get; set; }
    public TileEntityNetworkData? Entity { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt32(TileEntityId);
        writer.WriteBoolean(Exists);

        if (!Exists)
            return;

        (Entity ?? throw new InvalidDataException("Tile entity payload is required when Exists=true."))
            .Serialize(ref writer);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        TileEntityId = reader.ReadInt32();
        Exists = reader.ReadBoolean();
        Entity = Exists ? TileEntityNetworkData.Deserialize(ref reader) : null;
    }

    public override void Reset()
    {
        TileEntityId = 0;
        Exists = false;
        Entity?.Reset();
        Entity = null;
    }
}
