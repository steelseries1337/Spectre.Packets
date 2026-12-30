namespace Spectre.Packets.Player;

/// <summary>Which chest a player has open.</summary>
[Packet((byte)PacketTypes.SyncPlayerChestIndex, PacketDirection.ServerToClient)]
public sealed class SyncPlayerChestIndex : PacketBase
{
    public override byte Id => (byte)PacketTypes.SyncPlayerChestIndex;

    public byte PlayerSlot { get; set; }

    /// <summary>-1 none, -2 and -3 banks. The client ignores values below -3.</summary>
    public short ChestIndex { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        writer.WriteInt16(ChestIndex);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        ChestIndex = reader.ReadInt16();
    }
}
