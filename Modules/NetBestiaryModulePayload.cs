namespace Spectre.Packets.Modules;

/// <summary>Progress of one bestiary entry.</summary>
public sealed class NetBestiaryModulePayload : NetModulePayloadBase
{
    public override ushort ModuleId => (ushort)NetModuleIds.Bestiary;

    public BestiaryUnlockType UnlockType { get; set; }
    public short NpcNetId { get; set; }

    /// <summary>Only sent with <see cref="BestiaryUnlockType.Kill"/>.</summary>
    public int KillCount { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte((byte)UnlockType);
        writer.WriteInt16(NpcNetId);
        if (UnlockType == BestiaryUnlockType.Kill)
            writer.Write7BitEncodedInt(KillCount);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        UnlockType = (BestiaryUnlockType)reader.ReadByte();
        NpcNetId = reader.ReadInt16();
        KillCount = UnlockType == BestiaryUnlockType.Kill ? reader.Read7BitEncodedInt() : 0;
    }

    public override string ToString()
        => UnlockType == BestiaryUnlockType.Kill
            ? $"Bestiary(Unlock={UnlockType}, NpcNetId={NpcNetId}, KillCount={KillCount})"
            : $"Bestiary(Unlock={UnlockType}, NpcNetId={NpcNetId})";
}
