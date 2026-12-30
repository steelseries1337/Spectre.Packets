using Spectre.Packets.Types;

namespace Spectre.Packets.World;

/// <summary>One slot or the pose of a mannequin.</summary>
[Packet((byte)PacketTypes.TileEntityDisplayDollItemSync, PacketDirection.Both)]
public sealed class TileEntityDisplayDollItemSync : PacketBase
{
    public override byte Id => (byte)PacketTypes.TileEntityDisplayDollItemSync;

    public byte PlayerSlot { get; set; }
    public int TileEntityId { get; set; }
    public byte ItemIndex { get; set; }
    public DisplayDollItemSyncCommand Command { get; set; }

    /// <summary>Sent instead of <see cref="Item"/> when <see cref="Command"/> is Pose.</summary>
    public byte Pose { get; set; }
    public TileEntityItemData Item { get; } = new();

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        writer.WriteInt32(TileEntityId);
        writer.WriteByte(ItemIndex);
        writer.WriteByte((byte)Command);

        if (Command == DisplayDollItemSyncCommand.Pose)
        {
            writer.WriteByte(Pose);
            return;
        }

        Item.SerializeStackFirst(ref writer);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        TileEntityId = reader.ReadInt32();
        ItemIndex = reader.ReadByte();
        Command = (DisplayDollItemSyncCommand)reader.ReadByte();

        if (Command == DisplayDollItemSyncCommand.Pose)
        {
            Pose = reader.ReadByte();
            Item.Reset();
            return;
        }

        Pose = 0;
        Item.DeserializeStackFirst(ref reader);
    }

    public override void Reset()
    {
        PlayerSlot = 0;
        TileEntityId = 0;
        ItemIndex = 0;
        Command = DisplayDollItemSyncCommand.Equipment;
        Pose = 0;
        Item.Reset();
    }
}
