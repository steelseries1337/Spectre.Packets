using Spectre.Packets.Types;

namespace Spectre.Packets.Connection;

/// <summary>A progress line on the joining screen.</summary>
[Packet((byte)PacketTypes.Status, PacketDirection.ServerToClient)]
public sealed class Status : PacketBase
{
    public override byte Id => (byte)PacketTypes.Status;

    /// <summary>Added to the number of messages the client expects for its progress.</summary>
    public int StatusMax { get; set; }

    public NetworkText StatusTextValue { get; set; } = NetworkText.Empty;

    /// <summary>Bit 0 hides the percentage, bit 1 gives the text shadows.</summary>
    public BitsByte Flags { get; set; }

    /// <summary>The text as a string. Setting it stores a literal.</summary>
    public string StatusText
    {
        get => StatusTextValue.ToString();
        set => StatusTextValue = NetworkText.FromLiteral(value);
    }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt32(StatusMax);
        StatusTextValue.Serialize(ref writer);
        Flags.Write(ref writer);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        StatusMax = reader.ReadInt32();
        StatusTextValue = NetworkText.Deserialize(ref reader);
        Flags = BitsByte.Read(ref reader);
    }
}
