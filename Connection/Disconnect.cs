using Spectre.Packets.Types;

namespace Spectre.Packets.Connection;

/// <summary>Kicks the client, which shows the reason.</summary>
[Packet((byte)PacketTypes.Disconnect, PacketDirection.ServerToClient)]
public sealed class Disconnect : PacketBase
{
    public override byte Id => (byte)PacketTypes.Disconnect;

    public NetworkText ReasonValue { get; set; } = NetworkText.Empty;

    /// <summary>The reason as text. Setting it stores a literal.</summary>
    public string Reason
    {
        get => ReasonValue.ToString();
        set => ReasonValue = NetworkText.FromLiteral(value);
    }

    public override void Serialize(ref PacketWriter writer) => ReasonValue.Serialize(ref writer);

    public override void Deserialize(ref PacketReader reader) => ReasonValue = NetworkText.Deserialize(ref reader);
}
