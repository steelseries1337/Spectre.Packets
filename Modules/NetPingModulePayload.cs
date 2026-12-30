namespace Spectre.Packets.Modules;

/// <summary>A ping on the map, the server passes it on.</summary>
public sealed class NetPingModulePayload : NetModulePayloadBase
{
    public override ushort ModuleId => (ushort)NetModuleIds.Ping;

    /// <summary>In tiles.</summary>
    public float PositionX { get; set; }
    public float PositionY { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteSingle(PositionX);
        writer.WriteSingle(PositionY);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PositionX = reader.ReadSingle();
        PositionY = reader.ReadSingle();
    }

    public override string ToString() => $"Ping(X={PositionX}, Y={PositionY})";
}
