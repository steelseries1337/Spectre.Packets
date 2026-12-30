namespace Spectre.Packets.Npc;

/// <summary>A client asks for the name of a town NPC, the server answers with it.</summary>
[Packet((byte)PacketTypes.UpdateNPCName, PacketDirection.Both)]
public sealed class UpdateNpcName : PacketBase
{
    public override byte Id => (byte)PacketTypes.UpdateNPCName;

    public short NpcIndex { get; set; }
    public string GivenName { get; set; } = string.Empty;
    public int TownNpcVariationIndex { get; set; }

    /// <summary>Set it in the server's answer, or an empty name is left out. A client sends the index alone.</summary>
    public bool HasNameData { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt16(NpcIndex);

        if (HasNameData || !string.IsNullOrEmpty(GivenName))
        {
            writer.WriteString(GivenName);
            writer.WriteInt32(TownNpcVariationIndex);
        }
    }

    public override void Deserialize(ref PacketReader reader)
    {
        NpcIndex = reader.ReadInt16();

        HasNameData = !reader.End;
        GivenName = HasNameData ? reader.ReadString() : string.Empty;
        TownNpcVariationIndex = HasNameData ? reader.ReadInt32() : 0;
    }
}
