namespace Spectre.Packets.Player;

/// <summary>The area of the team spawn is loaded, the client moves the player there.</summary>
[Packet((byte)PacketTypes.ExtraSpawnSectionLoaded, PacketDirection.ServerToClient)]
public sealed class ExtraSpawnSectionLoaded : PacketBase
{
    public override byte Id => (byte)PacketTypes.ExtraSpawnSectionLoaded;

    public byte PlayerSlot { get; set; }

    public override void Serialize(ref PacketWriter writer) => writer.WriteByte(PlayerSlot);

    public override void Deserialize(ref PacketReader reader) => PlayerSlot = reader.ReadByte();
}
