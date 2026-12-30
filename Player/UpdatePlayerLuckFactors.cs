namespace Spectre.Packets.Player;

/// <summary>What a player's luck is made of. The server passes it on.</summary>
[Packet((byte)PacketTypes.UpdatePlayerLuckFactors, PacketDirection.Both)]
public sealed class UpdatePlayerLuckFactors : PacketBase
{
    public override byte Id => (byte)PacketTypes.UpdatePlayerLuckFactors;

    public byte PlayerSlot { get; set; }
    public int LadyBugLuckTimeLeft { get; set; }
    public float TorchLuck { get; set; }
    public byte LuckPotion { get; set; }
    public bool HasGardenGnomeNearby { get; set; }
    public bool BrokenMirrorBadLuck { get; set; }
    public float EquipmentBasedLuckBonus { get; set; }
    public float CoinLuck { get; set; }
    public byte KiteLuckLevel { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        writer.WriteInt32(LadyBugLuckTimeLeft);
        writer.WriteSingle(TorchLuck);
        writer.WriteByte(LuckPotion);
        writer.WriteBoolean(HasGardenGnomeNearby);
        writer.WriteBoolean(BrokenMirrorBadLuck);
        writer.WriteSingle(EquipmentBasedLuckBonus);
        writer.WriteSingle(CoinLuck);
        writer.WriteByte(KiteLuckLevel);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        LadyBugLuckTimeLeft = reader.ReadInt32();
        TorchLuck = reader.ReadSingle();
        LuckPotion = reader.ReadByte();
        HasGardenGnomeNearby = reader.ReadBoolean();
        BrokenMirrorBadLuck = reader.ReadBoolean();
        EquipmentBasedLuckBonus = reader.ReadSingle();
        CoinLuck = reader.ReadSingle();
        KiteLuckLevel = reader.ReadByte();
    }
}
