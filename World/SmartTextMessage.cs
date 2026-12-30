using Spectre.Packets.Types;

namespace Spectre.Packets.World;

/// <summary>A coloured chat message wrapped to a width.</summary>
[Packet((byte)PacketTypes.SmartTextMessage, PacketDirection.ServerToClient)]
public sealed class SmartTextMessage : PacketBase
{
    public override byte Id => (byte)PacketTypes.SmartTextMessage;

    public Color3 Color { get; set; }
    public NetworkText TextValue { get; set; } = NetworkText.Empty;

    /// <summary>In pixels.</summary>
    public short WidthLimit { get; set; }

    public string Text
    {
        get => TextValue.ToString();
        set => TextValue = NetworkText.FromLiteral(value);
    }

    public override void Serialize(ref PacketWriter writer)
    {
        Color.Write(ref writer);
        TextValue.Serialize(ref writer);
        writer.WriteInt16(WidthLimit);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        Color = Color3.Read(ref reader);
        TextValue = NetworkText.Deserialize(ref reader);
        WidthLimit = reader.ReadInt16();
    }
}
