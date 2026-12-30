using Spectre.Packets.Types;

namespace Spectre.Packets.World;

/// <summary>Floating text at a point, in pixels.</summary>
[Packet((byte)PacketTypes.CreateCombatTextExtended, PacketDirection.ServerToClient)]
public sealed class CreateCombatTextExtended : PacketBase
{
    public override byte Id => (byte)PacketTypes.CreateCombatTextExtended;

    public float X { get; set; }
    public float Y { get; set; }
    public Color3 Color { get; set; }
    public NetworkText TextValue { get; set; } = NetworkText.Empty;

    public string Text
    {
        get => TextValue.ToString();
        set => TextValue = NetworkText.FromLiteral(value);
    }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteSingle(X);
        writer.WriteSingle(Y);
        Color.Write(ref writer);
        TextValue.Serialize(ref writer);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        X = reader.ReadSingle();
        Y = reader.ReadSingle();
        Color = Color3.Read(ref reader);
        TextValue = NetworkText.Deserialize(ref reader);
    }
}
