namespace Spectre.Packets.World;

/// <summary>Which player an item in the world is reserved for.</summary>
[Packet((byte)PacketTypes.ItemOwner, PacketDirection.ServerToClient)]
public sealed class ItemOwner : PacketBase
{
    public override byte Id => (byte)PacketTypes.ItemOwner;

    public short ItemIndex { get; set; }
    public byte Owner { get; set; }

    /// <summary>Ticks the reservation for <see cref="Owner"/> lasts. Since protocol 325.</summary>
    public int TimeToKeepReservation { get; set; }

    /// <summary>The player <see cref="GrabDelayTime"/> applies to. Since protocol 325.</summary>
    public byte GrabDelayPlayer { get; set; }

    /// <summary>Ticks before <see cref="GrabDelayPlayer"/> may pick the item up. Since protocol 325.</summary>
    public int GrabDelayTime { get; set; }

    public float PositionX { get; set; }
    public float PositionY { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt16(ItemIndex);
        writer.WriteByte(Owner);
        writer.Write7BitEncodedInt(TimeToKeepReservation);
        writer.WriteByte(GrabDelayPlayer);
        writer.Write7BitEncodedInt(GrabDelayTime);
        writer.WriteSingle(PositionX);
        writer.WriteSingle(PositionY);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        ItemIndex = reader.ReadInt16();
        Owner = reader.ReadByte();
        TimeToKeepReservation = reader.Read7BitEncodedInt();
        GrabDelayPlayer = reader.ReadByte();
        GrabDelayTime = reader.Read7BitEncodedInt();
        PositionX = reader.ReadSingle();
        PositionY = reader.ReadSingle();
    }

    /// <summary>Writes the layout of protocols 315 to 324: index, owner and position.</summary>
    public void SerializeLegacy(ref PacketWriter writer)
    {
        writer.WriteInt16(ItemIndex);
        writer.WriteByte(Owner);
        writer.WriteSingle(PositionX);
        writer.WriteSingle(PositionY);
    }

    /// <summary>Reads the layout of protocols 315 to 324, the newer fields become zero.</summary>
    public void DeserializeLegacy(ref PacketReader reader)
    {
        ItemIndex = reader.ReadInt16();
        Owner = reader.ReadByte();
        TimeToKeepReservation = 0;
        GrabDelayPlayer = 0;
        GrabDelayTime = 0;
        PositionX = reader.ReadSingle();
        PositionY = reader.ReadSingle();
    }
}
