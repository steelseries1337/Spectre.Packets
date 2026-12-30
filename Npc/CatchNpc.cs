namespace Spectre.Packets.Npc;

/// <summary>A player caught an NPC with a net.</summary>
[Packet((byte)PacketTypes.CatchNPC, PacketDirection.ClientToServer)]
public sealed class CatchNpc : PacketBase
{
    public override byte Id => (byte)PacketTypes.CatchNPC;

    public short NpcIndex { get; set; }

    /// <summary>Until protocol 324. The server takes the sender instead.</summary>
    public byte PlayerSlot { get; set; }

    public override void Serialize(ref PacketWriter writer) => writer.WriteInt16(NpcIndex);

    public override void Deserialize(ref PacketReader reader) => NpcIndex = reader.ReadInt16();

    /// <summary>Writes the layout of protocols 315 to 324, with <see cref="PlayerSlot"/>.</summary>
    public void SerializeLegacy(ref PacketWriter writer)
    {
        writer.WriteInt16(NpcIndex);
        writer.WriteByte(PlayerSlot);
    }

    /// <summary>Reads the layout of protocols 315 to 324.</summary>
    public void DeserializeLegacy(ref PacketReader reader)
    {
        NpcIndex = reader.ReadInt16();
        PlayerSlot = reader.ReadByte();
    }
}
