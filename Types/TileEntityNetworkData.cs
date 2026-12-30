using Spectre.Packets.Internal;

namespace Spectre.Packets.Types;

/// <summary>A tile entity in a single update. Tile sections use <see cref="TileEntitySectionData"/>.</summary>
public abstract class TileEntityNetworkData
{
    public short TileX { get; set; }
    public short TileY { get; set; }

    public abstract TileEntityNetworkType Type { get; }

    public void Serialize(BinaryWriter writer) => BinaryInterop.Write(writer, Serialize);

    public void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte((byte)Type);
        writer.WriteInt16(TileX);
        writer.WriteInt16(TileY);
        SerializeExtra(ref writer);
    }

    public static TileEntityNetworkData Deserialize(BinaryReader reader) => BinaryInterop.Read(reader, Deserialize);

    public static TileEntityNetworkData Deserialize(ref PacketReader reader)
    {
        TileEntityNetworkData entity = Create((TileEntityNetworkType)reader.ReadByte());
        entity.TileX = reader.ReadInt16();
        entity.TileY = reader.ReadInt16();
        entity.DeserializeExtra(ref reader);
        return entity;
    }

    public virtual void Reset()
    {
        TileX = 0;
        TileY = 0;
    }

    protected virtual void SerializeExtra(ref PacketWriter writer)
    {
    }

    protected virtual void DeserializeExtra(ref PacketReader reader)
    {
    }

    private static TileEntityNetworkData Create(TileEntityNetworkType type) => type switch
    {
        TileEntityNetworkType.TrainingDummy => new TrainingDummyTileEntityData(),
        TileEntityNetworkType.ItemFrame => new ItemFrameTileEntityData(),
        TileEntityNetworkType.LogicSensor => new LogicSensorTileEntityData(),
        TileEntityNetworkType.DisplayDoll => new DisplayDollTileEntityData(),
        TileEntityNetworkType.WeaponsRack => new WeaponsRackTileEntityData(),
        TileEntityNetworkType.HatRack => new HatRackTileEntityData(),
        TileEntityNetworkType.FoodPlatter => new FoodPlatterTileEntityData(),
        TileEntityNetworkType.TeleportationPylon => new TeleportationPylonTileEntityData(),
        TileEntityNetworkType.DeadCellsDisplayJar => new DeadCellsDisplayJarTileEntityData(),
        TileEntityNetworkType.KiteAnchor => new KiteAnchorTileEntityData(),
        TileEntityNetworkType.CritterAnchor => new CritterAnchorTileEntityData(),
        _ => throw new InvalidDataException($"Unknown tile entity network type: {(byte)type}.")
    };
}
