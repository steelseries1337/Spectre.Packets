using Spectre.Packets.Types;

namespace Spectre.Packets.World;

/// <summary>Quick stack to nearby chests: the request, or the server's list of chests that refused.</summary>
[Packet((byte)PacketTypes.ForceItemIntoNearestChest, PacketDirection.Both)]
public sealed class ForceItemIntoNearestChest : PacketBase
{
    public override byte Id => (byte)PacketTypes.ForceItemIntoNearestChest;

    /// <summary>Not on the wire, reading tells the two apart by the length.</summary>
    public QuickStackPayloadKind PayloadKind { get; set; }

    /// <summary>Player item slots to stack, see <see cref="PlayerItemSlotID"/>. Only in a request.</summary>
    public short[] SlotIds { get; set; } = [];

    /// <summary>Only in a request.</summary>
    public bool SmartStack { get; set; }

    /// <summary>Chest indexes, only from the server.</summary>
    public ushort[] BlockedChestIds { get; set; } = [];

    public override void Serialize(ref PacketWriter writer)
    {
        switch (PayloadKind)
        {
            case QuickStackPayloadKind.ClientRequest:
                writer.WriteInt32(SlotIds.Length);
                foreach (short slotId in SlotIds)
                    writer.WriteInt16(slotId);
                writer.WriteBoolean(SmartStack);
                break;

            case QuickStackPayloadKind.BlockedChests:
                writer.WriteInt32(BlockedChestIds.Length);
                foreach (ushort chestId in BlockedChestIds)
                    writer.WriteUInt16(chestId);
                break;

            default:
                throw new InvalidDataException($"Unsupported quick stack payload kind: {PayloadKind}.");
        }
    }

    public override void Deserialize(ref PacketReader reader)
    {
        int count = reader.ReadInt32();
        if (count < 0)
            throw new InvalidDataException("Quick stack packet contains an invalid item count.");

        long idBytes = (long)count * sizeof(short);
        if (reader.RemainingCount == idBytes + sizeof(byte))
        {
            PayloadKind = QuickStackPayloadKind.ClientRequest;
            SlotIds = new short[count];
            for (int i = 0; i < count; i++)
                SlotIds[i] = reader.ReadInt16();

            SmartStack = reader.ReadBoolean();
            BlockedChestIds = [];
            return;
        }

        if (reader.RemainingCount == idBytes)
        {
            PayloadKind = QuickStackPayloadKind.BlockedChests;
            BlockedChestIds = new ushort[count];
            for (int i = 0; i < count; i++)
                BlockedChestIds[i] = reader.ReadUInt16();

            SlotIds = [];
            SmartStack = false;
            return;
        }

        throw new InvalidDataException(
            $"Quick stack packet has an unexpected payload length. Count={count}, remaining={reader.RemainingCount}.");
    }

    public override void Reset()
    {
        PayloadKind = default;
        SlotIds = [];
        SmartStack = false;
        BlockedChestIds = [];
    }
}
