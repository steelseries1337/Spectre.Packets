namespace Spectre.Packets.Player;

/// <summary>A team picked in the menu. Like <see cref="PlayerTeam"/>, but may teleport to the team spawn.</summary>
[Packet((byte)PacketTypes.TeamChangeFromUI, PacketDirection.ClientToServer)]
public sealed class TeamChangeFromUI : PacketBase
{
    public override byte Id => (byte)PacketTypes.TeamChangeFromUI;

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
