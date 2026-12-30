namespace Spectre.Packets.Player;

/// <summary>The NPC a player's minions are told to attack. The server passes it on.</summary>
[Packet((byte)PacketTypes.MinionAttackTargetUpdate, PacketDirection.Both)]
public sealed class MinionAttackTargetUpdate : PacketBase
{
    public override byte Id => (byte)PacketTypes.MinionAttackTargetUpdate;

    public byte PlayerSlot { get; set; }

    /// <summary>-1 for none.</summary>
    public short TargetNpcIndex { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        writer.WriteInt16(TargetNpcIndex);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        TargetNpcIndex = reader.ReadInt16();
    }
}
