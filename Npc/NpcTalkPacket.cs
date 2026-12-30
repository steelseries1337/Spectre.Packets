namespace Spectre.Packets.Packets;

/// <summary>The NPC a player is talking to.</summary>
[Packet((byte)PacketTypes.NpcTalk, PacketDirection.Both)]
public sealed class NpcTalkPacket : PacketBase
{
    public override byte Id => (byte)PacketTypes.NpcTalk;

    public byte PlayerSlot { get; set; }

    /// <summary>-1 when the player stops talking.</summary>
    public short NpcIndex { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        writer.WriteInt16(NpcIndex);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        NpcIndex = reader.ReadInt16();
    }

    public override string ToString()
        => $"NpcTalk(Player={PlayerSlot}, NpcIndex={NpcIndex})";
}
