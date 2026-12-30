namespace Spectre.Packets.Player;

/// <summary>The spot a player's minions are told to stay at. The server passes it on.</summary>
[Packet((byte)PacketTypes.UpdateMinionTarget, PacketDirection.Both)]
public sealed class UpdateMinionTarget : PacketBase
{
    public override byte Id => (byte)PacketTypes.UpdateMinionTarget;

    public byte PlayerSlot { get; set; }

    /// <summary>In pixels.</summary>
    public float TargetX { get; set; }
    public float TargetY { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        writer.WriteSingle(TargetX);
        writer.WriteSingle(TargetY);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        TargetX = reader.ReadSingle();
        TargetY = reader.ReadSingle();
    }
}
