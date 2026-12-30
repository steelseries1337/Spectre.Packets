using Spectre.Packets.Types;

namespace Spectre.Packets.Player;

/// <summary>A player died. The server passes it on.</summary>
[Packet((byte)PacketTypes.PlayerDeathV2, PacketDirection.Both)]
public sealed class PlayerDeathV2 : PacketBase
{
    public override byte Id => (byte)PacketTypes.PlayerDeathV2;

    public byte PlayerSlot { get; set; }
    public PlayerDeathReasonData Reason { get; } = new();
    public short Damage { get; set; }
    public sbyte HitDirection { get; set; }
    public bool IsPvp { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        Reason.Serialize(ref writer);
        writer.WriteInt16(Damage);
        writer.WriteByte((byte)(HitDirection + 1));

        BitsByte flags = 0;
        flags[0] = IsPvp;
        flags.Write(ref writer);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        Reason.Deserialize(ref reader);
        Damage = reader.ReadInt16();
        HitDirection = (sbyte)(reader.ReadByte() - 1);
        IsPvp = BitsByte.Read(ref reader)[0];
    }

    public override void Reset()
    {
        PlayerSlot = 0;
        Reason.Reset();
        Damage = 0;
        HitDirection = 0;
        IsPvp = false;
    }
}
