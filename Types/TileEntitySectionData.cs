using Spectre.Packets.Internal;

namespace Spectre.Packets.Types;

/// <summary>A tile entity in a tile section, with its id and the state single updates leave out.</summary>
public abstract class TileEntitySectionData
{
    public short TileX { get; set; }
    public short TileY { get; set; }

    public abstract TileEntityNetworkType Type { get; }

    public void Serialize(BinaryWriter writer, int entityId)
        => BinaryInterop.Write(writer, (ref PacketWriter target) => Serialize(ref target, entityId));

    public void Serialize(ref PacketWriter writer, int entityId)
    {
        writer.WriteByte((byte)Type);
        writer.WriteInt32(entityId);
        writer.WriteInt16(TileX);
        writer.WriteInt16(TileY);
        SerializeExtra(ref writer);
    }

    public static TileSectionTileEntityEntry Deserialize(BinaryReader reader) => BinaryInterop.Read(reader, Deserialize);

    public static TileSectionTileEntityEntry Deserialize(ref PacketReader reader)
    {
        TileEntityNetworkType type = (TileEntityNetworkType)reader.ReadByte();
        int entityId = reader.ReadInt32();
        TileEntitySectionData data = Create(type);
        data.TileX = reader.ReadInt16();
        data.TileY = reader.ReadInt16();
        data.DeserializeExtra(ref reader);
        return new TileSectionTileEntityEntry { EntityId = entityId, Data = data };
    }

    protected virtual void SerializeExtra(ref PacketWriter writer)
    {
    }

    protected virtual void DeserializeExtra(ref PacketReader reader)
    {
    }

    private static TileEntitySectionData Create(TileEntityNetworkType type) => type switch
    {
        TileEntityNetworkType.TrainingDummy => new TrainingDummyTileEntitySectionData(),
        TileEntityNetworkType.ItemFrame => new ItemFrameTileEntitySectionData(),
        TileEntityNetworkType.LogicSensor => new LogicSensorTileEntitySectionData(),
        TileEntityNetworkType.DisplayDoll => new DisplayDollTileEntitySectionData(),
        TileEntityNetworkType.WeaponsRack => new WeaponsRackTileEntitySectionData(),
        TileEntityNetworkType.HatRack => new HatRackTileEntitySectionData(),
        TileEntityNetworkType.FoodPlatter => new FoodPlatterTileEntitySectionData(),
        TileEntityNetworkType.TeleportationPylon => new TeleportationPylonTileEntitySectionData(),
        TileEntityNetworkType.DeadCellsDisplayJar => new DeadCellsDisplayJarTileEntitySectionData(),
        TileEntityNetworkType.KiteAnchor => new KiteAnchorTileEntitySectionData(),
        TileEntityNetworkType.CritterAnchor => new CritterAnchorTileEntitySectionData(),
        _ => throw new InvalidDataException($"Unknown tile entity section type: {(byte)type}.")
    };
}
