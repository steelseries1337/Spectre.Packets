namespace Spectre.Packets.Player;

/// <summary>Asks the server to teleport the sender to a place it picks.</summary>
[Packet((byte)PacketTypes.TeleportationPotion, PacketDirection.ClientToServer)]
public sealed class TeleportationPotion : PacketBase
{
    public override byte Id => (byte)PacketTypes.TeleportationPotion;

    /// <summary>0 Teleportation Potion, 1 Magic Conch, 2 Demon Conch, 3 Shellphone spawn, 4 no space.</summary>
    public byte Action { get; set; }

    public override void Serialize(ref PacketWriter writer) => writer.WriteByte(Action);

    public override void Deserialize(ref PacketReader reader) => Action = reader.ReadByte();
}
