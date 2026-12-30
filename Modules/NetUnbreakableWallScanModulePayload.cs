namespace Spectre.Packets.Modules;

/// <summary>Whether a player is surrounded by walls that cannot be broken.</summary>
public sealed class NetUnbreakableWallScanModulePayload : NetModulePayloadBase
{
    public override ushort ModuleId => (ushort)NetModuleIds.UnbreakableWallScan;

    public byte PlayerSlot { get; set; }
    public bool InsideUnbreakableWalls { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        writer.WriteBoolean(InsideUnbreakableWalls);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        InsideUnbreakableWalls = reader.ReadBoolean();
    }

    public override string ToString()
        => $"UnbreakableWallScan(Player={PlayerSlot}, Inside={InsideUnbreakableWalls})";
}
