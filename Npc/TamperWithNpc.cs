namespace Spectre.Packets.Npc;

/// <summary>Changes the state of an NPC on the client.</summary>
[Packet((byte)PacketTypes.TamperWithNPC, PacketDirection.ServerToClient)]
public sealed class TamperWithNpc : PacketBase
{
    public override byte Id => (byte)PacketTypes.TamperWithNPC;

    public ushort NpcIndex { get; set; }

    /// <summary>1 makes it immune, no other value is used.</summary>
    public byte Action { get; set; }

    /// <summary>In ticks, sent for action 1.</summary>
    public int ImmuneTime { get; set; }

    /// <summary>Player the immunity is against.</summary>
    public short FromWho { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteUInt16(NpcIndex);
        writer.WriteByte(Action);

        if (Action == 1)
        {
            writer.WriteInt32(ImmuneTime);
            writer.WriteInt16(FromWho);
        }
    }

    public override void Deserialize(ref PacketReader reader)
    {
        NpcIndex = reader.ReadUInt16();
        Action = reader.ReadByte();

        bool hasImmunity = Action == 1 && !reader.End;
        ImmuneTime = hasImmunity ? reader.ReadInt32() : 0;
        FromWho = hasImmunity ? reader.ReadInt16() : (short)0;
    }
}
