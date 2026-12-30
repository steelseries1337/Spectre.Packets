using Spectre.Packets.Types;

namespace Spectre.Packets.World;

/// <summary>A floating number.</summary>
[Packet((byte)PacketTypes.CreateCombatText, PacketDirection.ServerToClient)]
public sealed class CreateCombatText : PacketBase
{
    public override byte Id => (byte)PacketTypes.CreateCombatText;

    /// <summary>In pixels, like <see cref="Y"/>.</summary>
    public float X { get; set; }
    public float Y { get; set; }
    public Color3 Color { get; set; }
    public int Amount { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteSingle(X);
        writer.WriteSingle(Y);
        Color.Write(ref writer);
        writer.WriteInt32(Amount);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        X = reader.ReadSingle();
        Y = reader.ReadSingle();
        Color = Color3.Read(ref reader);
        Amount = reader.ReadInt32();
    }
}
