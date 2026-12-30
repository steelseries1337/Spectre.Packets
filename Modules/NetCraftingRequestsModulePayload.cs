namespace Spectre.Packets.Modules;

/// <summary>Asks the server to take ingredients from chests, or its yes or no.</summary>
public sealed class NetCraftingRequestsModulePayload : NetModulePayloadBase
{
    public override ushort ModuleId => (ushort)NetModuleIds.CraftingRequests;

    public CraftingRequestsMessageKind Kind { get; private set; } = CraftingRequestsMessageKind.Request;
    public List<CraftingRequestItemData> RequestedItems { get; } = [];

    /// <summary>Negative indices are banks, which the server skips.</summary>
    public List<int> ChestIndices { get; } = [];
    public bool Approved { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        if (Kind == CraftingRequestsMessageKind.Response)
        {
            writer.WriteBoolean(Approved);
            return;
        }

        writer.Write7BitEncodedInt(RequestedItems.Count);
        for (int i = 0; i < RequestedItems.Count; i++)
            RequestedItems[i].Serialize(ref writer);

        writer.Write7BitEncodedInt(ChestIndices.Count);
        for (int i = 0; i < ChestIndices.Count; i++)
            writer.Write7BitEncodedInt(ChestIndices[i]);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        // Nothing marks a response, but a request has two counts and is never one byte long.
        if (reader.RemainingCount == 1)
        {
            SetResponse(reader.ReadBoolean());
            return;
        }

        SetRequest();

        int itemCount = ReadCount(ref reader);
        for (int i = 0; i < itemCount; i++)
        {
            CraftingRequestItemData item = new();
            item.Deserialize(ref reader);
            RequestedItems.Add(item);
        }

        int chestCount = ReadCount(ref reader);
        for (int i = 0; i < chestCount; i++)
            ChestIndices.Add(reader.Read7BitEncodedInt());

        reader.EnsureFullyConsumed();
    }

    public void SetRequest()
    {
        Kind = CraftingRequestsMessageKind.Request;
        Approved = false;
        RequestedItems.Clear();
        ChestIndices.Clear();
    }

    public void SetResponse(bool approved)
    {
        Kind = CraftingRequestsMessageKind.Response;
        Approved = approved;
        RequestedItems.Clear();
        ChestIndices.Clear();
    }

    public override string ToString()
        => Kind == CraftingRequestsMessageKind.Request
            ? $"CraftingRequests(Requests={RequestedItems.Count}, Chests={ChestIndices.Count})"
            : $"CraftingRequests(Response Approved={Approved})";

    private static int ReadCount(ref PacketReader reader)
    {
        int count = reader.Read7BitEncodedInt();
        return count >= 0 ? count : throw new InvalidDataException($"A crafting request cannot have {count} entries.");
    }
}
