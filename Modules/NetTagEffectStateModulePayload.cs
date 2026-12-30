namespace Spectre.Packets.Modules;

/// <summary>Whip tag effects of a player. Until protocol 324.</summary>
public sealed class NetTagEffectStateModulePayload : NetModulePayloadBase
{
    private const byte ListEnd = 200;

    /// <summary>The id of the legacy numbering, later games have no such module.</summary>
    public override ushort ModuleId => (ushort)LegacyNetModuleIds.TagEffectState;

    public byte PlayerSlot { get; set; }
    public TagEffectStateMessageType MessageType { get; set; }
    public short ActiveEffectType { get; set; }
    public byte NpcIndex { get; set; }

    /// <summary>What ends the list in place of an NPC index, from 200 up.</summary>
    public byte TagTimesTerminator { get; set; } = ListEnd;
    public byte ProcTimesTerminator { get; set; } = ListEnd;
    public bool IncludesProcTimes { get; set; }
    public List<SparseNpcTimeData> TagTimes { get; } = [];
    public List<SparseNpcTimeData> ProcTimes { get; } = [];

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        writer.WriteByte((byte)MessageType);

        switch (MessageType)
        {
            case TagEffectStateMessageType.FullState:
                writer.WriteInt16(ActiveEffectType);
                WriteSparseArray(ref writer, TagTimes, TagTimesTerminator);
                if (IncludesProcTimes || ProcTimes.Count > 0)
                    WriteSparseArray(ref writer, ProcTimes, ProcTimesTerminator);
                break;

            case TagEffectStateMessageType.ChangeActiveEffect:
                writer.WriteInt16(ActiveEffectType);
                break;

            case TagEffectStateMessageType.ApplyTagToNpc:
            case TagEffectStateMessageType.EnableProcOnNpc:
            case TagEffectStateMessageType.ClearProcOnNpc:
                writer.WriteByte(NpcIndex);
                break;
        }
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        MessageType = (TagEffectStateMessageType)reader.ReadByte();
        TagTimes.Clear();
        ProcTimes.Clear();
        IncludesProcTimes = false;

        switch (MessageType)
        {
            case TagEffectStateMessageType.FullState:
                ActiveEffectType = reader.ReadInt16();
                TagTimesTerminator = ReadSparseArray(ref reader, TagTimes);
                IncludesProcTimes = !reader.End;
                ProcTimesTerminator = IncludesProcTimes ? ReadSparseArray(ref reader, ProcTimes) : TagTimesTerminator;
                break;

            case TagEffectStateMessageType.ChangeActiveEffect:
                ActiveEffectType = reader.ReadInt16();
                break;

            case TagEffectStateMessageType.ApplyTagToNpc:
            case TagEffectStateMessageType.EnableProcOnNpc:
            case TagEffectStateMessageType.ClearProcOnNpc:
                NpcIndex = reader.ReadByte();
                break;
        }
    }

    public override string ToString() => $"TagEffectState(Type={MessageType}, Player={PlayerSlot})";

    private static void WriteSparseArray(ref PacketWriter writer, List<SparseNpcTimeData> entries, byte terminator)
    {
        for (int i = 0; i < entries.Count; i++)
            entries[i].Serialize(ref writer);

        writer.WriteByte(terminator);
    }

    private static byte ReadSparseArray(ref PacketReader reader, List<SparseNpcTimeData> entries)
    {
        while (true)
        {
            byte index = reader.ReadByte();
            if (index >= ListEnd)
                return index;

            SparseNpcTimeData entry = new()
            {
                NpcIndex = index,
                TimeLeft = reader.ReadInt32()
            };
            entries.Add(entry);
        }
    }
}
