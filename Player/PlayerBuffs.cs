namespace Spectre.Packets.Player;

/// <summary>All active buffs of a player. The server passes it on.</summary>
[Packet((byte)PacketTypes.PlayerBuff, PacketDirection.Both)]
public sealed class PlayerBuffs : PacketBase
{
    public const int MaxBuffSlots = 44;

    public override byte Id => (byte)PacketTypes.PlayerBuff;

    public byte PlayerSlot { get; set; }

    /// <summary>Zeros are skipped when written, the list ends with a zero on the wire.</summary>
    public ushort[] BuffTypes { get; set; } = new ushort[MaxBuffSlots];

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);

        foreach (ushort buffType in BuffTypes.AsSpan(0, Math.Min(BuffTypes.Length, MaxBuffSlots)))
        {
            if (buffType != 0)
                writer.WriteUInt16(buffType);
        }

        writer.WriteUInt16(0);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();

        ushort[] buffTypes = new ushort[MaxBuffSlots];
        int index = 0;

        while (true)
        {
            ushort buffType = reader.ReadUInt16();
            if (buffType == 0)
                break;

            if (index < MaxBuffSlots)
                buffTypes[index++] = buffType;
        }

        BuffTypes = buffTypes;
    }
}
