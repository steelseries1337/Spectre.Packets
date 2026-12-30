using Spectre.Packets.Types;

namespace Spectre.Packets.World;

/// <summary>The text of a sign. From a client it changes the sign.</summary>
[Packet((byte)PacketTypes.SignNew, PacketDirection.Both)]
public sealed class SignNew : PacketBase
{
    public override byte Id => (byte)PacketTypes.SignNew;

    public short SignIndex { get; set; }
    public short TileX { get; set; }
    public short TileY { get; set; }
    public string Text { get; set; } = string.Empty;

    /// <summary>This client opens the sign. The server puts the editor here when the text changed.</summary>
    public byte PlayerSlot { get; set; }

    /// <summary>Bit 0 keeps the sign from opening.</summary>
    public BitsByte Flags { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt16(SignIndex);
        writer.WriteInt16(TileX);
        writer.WriteInt16(TileY);
        writer.WriteString(Text);
        writer.WriteByte(PlayerSlot);
        Flags.Write(ref writer);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        SignIndex = reader.ReadInt16();
        TileX = reader.ReadInt16();
        TileY = reader.ReadInt16();
        Text = reader.ReadString();
        PlayerSlot = reader.ReadByte();
        Flags = BitsByte.Read(ref reader);
    }
}
