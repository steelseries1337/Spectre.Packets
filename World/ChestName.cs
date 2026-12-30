namespace Spectre.Packets.World;

/// <summary>The chest a player has open, or a new name for it.</summary>
[Packet((byte)PacketTypes.ChestOpen, PacketDirection.Both)]
public sealed class ChestName : PacketBase
{
    private const byte MaxNameLength = 20;
    private const byte ClearsName = 255;

    public override byte Id => (byte)PacketTypes.ChestOpen;

    /// <summary>-1 when no chest is open.</summary>
    public short ChestIndex { get; set; }

    public short ChestX { get; set; }
    public short ChestY { get; set; }

    /// <summary>0 keeps the name, 255 clears it. Any other value is replaced by the length of <see cref="Name"/>.</summary>
    public byte NameLength { get; set; }

    /// <summary>At most 20 characters, a longer name is not sent.</summary>
    public string Name { get; set; } = string.Empty;

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt16(ChestIndex);
        writer.WriteInt16(ChestX);
        writer.WriteInt16(ChestY);

        if (Name is { Length: > 0 and <= MaxNameLength })
        {
            writer.WriteByte((byte)Name.Length);
            writer.WriteString(Name);
        }
        else
        {
            writer.WriteByte(NameLength == ClearsName ? ClearsName : (byte)0);
        }
    }

    public override void Deserialize(ref PacketReader reader)
    {
        ChestIndex = reader.ReadInt16();
        ChestX = reader.ReadInt16();
        ChestY = reader.ReadInt16();
        NameLength = reader.ReadByte();
        Name = NameLength is > 0 and <= MaxNameLength ? reader.ReadString() : string.Empty;
    }
}
