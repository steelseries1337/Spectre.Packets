namespace Spectre.Packets.Player;

/// <summary>A Nebula booster was picked up. The server sends it to every client.</summary>
[Packet((byte)PacketTypes.NebulaLevelUp, PacketDirection.Both)]
public sealed class NebulaLevelUp : PacketBase
{
    public override byte Id => (byte)PacketTypes.NebulaLevelUp;

    public byte PlayerSlot { get; set; }

    /// <summary>First buff id of the booster: 173 life, 176 mana, 179 damage.</summary>
    public ushort LevelType { get; set; }

    /// <summary>Where it was picked up, in pixels. Players near it benefit.</summary>
    public float PositionX { get; set; }
    public float PositionY { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        writer.WriteUInt16(LevelType);
        writer.WriteSingle(PositionX);
        writer.WriteSingle(PositionY);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        LevelType = reader.ReadUInt16();
        PositionX = reader.ReadSingle();
        PositionY = reader.ReadSingle();
    }
}
