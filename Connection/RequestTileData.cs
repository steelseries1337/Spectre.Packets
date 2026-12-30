namespace Spectre.Packets.Connection;

/// <summary>Asks for world info and the tiles around the spawn point.</summary>
[Packet((byte)PacketTypes.TileGetSection, PacketDirection.ClientToServer)]
public sealed class RequestTileData : PacketBase
{
    public override byte Id => (byte)PacketTypes.TileGetSection;

    /// <summary>Tile position of the player's own spawn, -1 for none.</summary>
    public int X { get; set; } = -1;
    public int Y { get; set; } = -1;

    /// <summary>Used on team spawn worlds to send that team's spawn as well.</summary>
    public byte Team { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt32(X);
        writer.WriteInt32(Y);
        writer.WriteByte(Team);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        X = reader.ReadInt32();
        Y = reader.ReadInt32();
        Team = reader.ReadByte();
    }
}
