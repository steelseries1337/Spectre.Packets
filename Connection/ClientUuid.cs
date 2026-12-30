namespace Spectre.Packets.Connection;

/// <summary>Sent by the client while joining. The game's server reads the value and drops it.</summary>
[Packet((byte)PacketTypes.ClientUUID, PacketDirection.ClientToServer)]
public sealed class ClientUuid : PacketBase
{
    public override byte Id => (byte)PacketTypes.ClientUUID;

    public string Uuid { get; set; } = string.Empty;

    public override void Serialize(ref PacketWriter writer) => writer.WriteString(Uuid);
    public override void Deserialize(ref PacketReader reader) => Uuid = reader.ReadString();
}
