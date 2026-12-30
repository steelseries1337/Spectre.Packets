using Spectre.Packets.Types;

namespace Spectre.Packets.Player;

/// <summary>Teleports a player or an NPC. A client the server teleports answers with kind 3.</summary>
[Packet((byte)PacketTypes.Teleport, PacketDirection.Both)]
public sealed class Teleport : PacketBase
{
    public override byte Id => (byte)PacketTypes.Teleport;

    /// <summary>Bits 0-1 kind, bit 2 keep the current position, bit 3 <see cref="ExtraInfo"/> follows.</summary>
    public BitsByte Flags { get; set; }

    /// <summary>Player or NPC index. The server uses the sender's own slot.</summary>
    public short EntityId { get; set; }
    public float PositionX { get; set; }
    public float PositionY { get; set; }

    /// <summary>Which teleport effect to play.</summary>
    public byte Style { get; set; }

    /// <summary>Only written when bit 3 of <see cref="Flags"/> is set.</summary>
    public int ExtraInfo { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        Flags.Write(ref writer);
        writer.WriteInt16(EntityId);
        writer.WriteSingle(PositionX);
        writer.WriteSingle(PositionY);
        writer.WriteByte(Style);

        if (Flags[3])
            writer.WriteInt32(ExtraInfo);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        Flags = BitsByte.Read(ref reader);
        EntityId = reader.ReadInt16();
        PositionX = reader.ReadSingle();
        PositionY = reader.ReadSingle();
        Style = reader.ReadByte();
        ExtraInfo = Flags[3] ? reader.ReadInt32() : 0;
    }
}
