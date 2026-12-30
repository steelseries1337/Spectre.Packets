namespace Spectre.Packets.Player;

/// <summary>Switches a player to a loadout. The server passes it on.</summary>
[Packet((byte)PacketTypes.SyncLoadout, PacketDirection.Both)]
public sealed class PlayerLoadout : PacketBase
{
    public override byte Id => (byte)PacketTypes.SyncLoadout;

    public byte PlayerSlot { get; set; }

    /// <summary>0 to 2.</summary>
    public byte LoadoutIndex { get; set; }

    /// <summary>Bit n hides the accessory in slot n.</summary>
    public ushort HideVisibleAccessory { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        writer.WriteByte(LoadoutIndex);
        writer.WriteUInt16(HideVisibleAccessory);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        LoadoutIndex = reader.ReadByte();
        HideVisibleAccessory = reader.ReadUInt16();
    }
}
