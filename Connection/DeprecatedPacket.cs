namespace Spectre.Packets.Connection;

/// <summary>Debug commands, acted on only when debug commands are enabled. The class keeps its old name.</summary>
[Packet((byte)PacketTypes.Deprecated, PacketDirection.Both)]
public sealed class DeprecatedPacket : PacketBase
{
    public override byte Id => (byte)PacketTypes.DevCommands;

    /// <summary>A slash command such as "/setserverping".</summary>
    public string Command { get; set; } = string.Empty;

    public int IntValue { get; set; }

    /// <summary>The argument of the command, the game truncates it to an integer.</summary>
    public float FloatValue1 { get; set; }

    /// <summary>Read and ignored by the game.</summary>
    public float FloatValue2 { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteString(Command);
        writer.WriteInt32(IntValue);
        writer.WriteSingle(FloatValue1);
        writer.WriteSingle(FloatValue2);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        Command = reader.ReadString();
        IntValue = reader.ReadInt32();
        FloatValue1 = reader.ReadSingle();
        FloatValue2 = reader.ReadSingle();
    }
}
