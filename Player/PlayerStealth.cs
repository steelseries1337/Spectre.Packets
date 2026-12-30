namespace Spectre.Packets.Player;

/// <summary>Stealth of a player. The server passes it on.</summary>
[Packet((byte)PacketTypes.PlayerStealth, PacketDirection.Both)]
public sealed class PlayerStealth : PacketBase
{
    public override byte Id => (byte)PacketTypes.PlayerStealth;

    public byte PlayerSlot { get; set; }
    public float Stealth { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        writer.WriteSingle(Stealth);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        Stealth = reader.ReadSingle();
    }
}
