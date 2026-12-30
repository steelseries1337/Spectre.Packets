namespace Spectre.Packets.Player;

/// <summary>Team of a player. The server passes it on and tells the old and new team in chat.</summary>
[Packet((byte)PacketTypes.PlayerTeam, PacketDirection.Both)]
public sealed class PlayerTeam : PacketBase
{
    public override byte Id => (byte)PacketTypes.PlayerTeam;

    public byte PlayerSlot { get; set; }

    /// <summary>0 none, 1 red, 2 green, 3 blue, 4 yellow, 5 pink.</summary>
    public byte Team { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        writer.WriteByte(Team);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        Team = reader.ReadByte();
    }
}
