using Spectre.Packets.Internal;

namespace Spectre.Packets.Types;

/// <summary>Why a player was hurt or died. A field that is null is not sent.</summary>
public sealed class PlayerDeathReasonData
{
    public short? SourcePlayerIndex { get; set; }
    public short? SourceNpcIndex { get; set; }
    public short? SourceProjectileLocalIndex { get; set; }
    public byte? SourceOtherIndex { get; set; }
    public short? SourceProjectileType { get; set; }
    public short? SourceItemType { get; set; }
    public byte? SourceItemPrefix { get; set; }
    public string? SourceCustomReason { get; set; }

    public void Serialize(BinaryWriter writer) => BinaryInterop.Write(writer, Serialize);

    public void Serialize(ref PacketWriter writer)
    {
        BitsByte flags = BuildFlags();
        flags.Write(ref writer);

        if (flags[0])
            writer.WriteInt16(SourcePlayerIndex!.Value);

        if (flags[1])
            writer.WriteInt16(SourceNpcIndex!.Value);

        if (flags[2])
            writer.WriteInt16(SourceProjectileLocalIndex!.Value);

        if (flags[3])
            writer.WriteByte(SourceOtherIndex!.Value);

        if (flags[4])
            writer.WriteInt16(SourceProjectileType!.Value);

        if (flags[5])
            writer.WriteInt16(SourceItemType!.Value);

        if (flags[6])
            writer.WriteByte(SourceItemPrefix!.Value);

        if (flags[7])
            writer.WriteString(SourceCustomReason);
    }

    public void Deserialize(BinaryReader reader) => BinaryInterop.Read(reader, Deserialize);

    public void Deserialize(ref PacketReader reader)
    {
        BitsByte flags = BitsByte.Read(ref reader);
        SourcePlayerIndex = flags[0] ? reader.ReadInt16() : null;
        SourceNpcIndex = flags[1] ? reader.ReadInt16() : null;
        SourceProjectileLocalIndex = flags[2] ? reader.ReadInt16() : null;
        SourceOtherIndex = flags[3] ? reader.ReadByte() : null;
        SourceProjectileType = flags[4] ? reader.ReadInt16() : null;
        SourceItemType = flags[5] ? reader.ReadInt16() : null;
        SourceItemPrefix = flags[6] ? reader.ReadByte() : null;
        SourceCustomReason = flags[7] ? reader.ReadString() : null;
    }

    public void Reset()
    {
        SourcePlayerIndex = null;
        SourceNpcIndex = null;
        SourceProjectileLocalIndex = null;
        SourceOtherIndex = null;
        SourceProjectileType = null;
        SourceItemType = null;
        SourceItemPrefix = null;
        SourceCustomReason = null;
    }

    private BitsByte BuildFlags()
    {
        BitsByte flags = 0;
        flags[0] = SourcePlayerIndex.HasValue;
        flags[1] = SourceNpcIndex.HasValue;
        flags[2] = SourceProjectileLocalIndex.HasValue;
        flags[3] = SourceOtherIndex.HasValue;
        flags[4] = SourceProjectileType.HasValue;
        flags[5] = SourceItemType.HasValue;
        flags[6] = SourceItemPrefix.HasValue;
        flags[7] = SourceCustomReason is not null;
        return flags;
    }
}
