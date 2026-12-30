using Spectre.Packets.Types;

namespace Spectre.Packets.Player;

/// <summary>A hit on a player. The server passes it on, hits on others only when both use PvP.</summary>
[Packet((byte)PacketTypes.PlayerHurtV2, PacketDirection.Both)]
public sealed class PlayerHurtV2 : PacketBase
{
    public override byte Id => (byte)PacketTypes.PlayerHurtV2;

    public byte PlayerSlot { get; set; }
    public PlayerDeathReasonData Reason { get; } = new();
    public short Damage { get; set; }
    public sbyte HitDirection { get; set; }
    public bool IsCritical { get; set; }
    public bool IsPvp { get; set; }

    /// <summary>Since protocol 329, false before.</summary>
    public bool IsDodgeable { get; set; }

    /// <summary>Which immunity cooldown the hit uses, -1 for the general one.</summary>
    public sbyte HitContext { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        Reason.Serialize(ref writer);
        writer.WriteInt16(Damage);
        writer.WriteByte((byte)(HitDirection + 1));

        BitsByte flags = 0;
        flags[0] = IsCritical;
        flags[1] = IsPvp;
        flags[2] = IsDodgeable;
        flags.Write(ref writer);

        writer.WriteSByte(HitContext);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        Reason.Deserialize(ref reader);
        Damage = reader.ReadInt16();
        HitDirection = (sbyte)(reader.ReadByte() - 1);

        BitsByte flags = BitsByte.Read(ref reader);
        IsCritical = flags[0];
        IsPvp = flags[1];
        IsDodgeable = flags[2];

        HitContext = reader.ReadSByte();
    }

    public override void Reset()
    {
        PlayerSlot = 0;
        Reason.Reset();
        Damage = 0;
        HitDirection = 0;
        IsCritical = false;
        IsPvp = false;
        IsDodgeable = false;
        HitContext = 0;
    }
}
