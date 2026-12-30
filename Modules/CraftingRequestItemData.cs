using Spectre.Packets.Internal;

namespace Spectre.Packets.Modules;

public sealed class CraftingRequestItemData
{
    public int ItemIdOrRecipeGroup { get; set; }
    public int Stack { get; set; }

    public void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt32(ItemIdOrRecipeGroup);
        writer.Write7BitEncodedInt(Stack);
    }

    public void Deserialize(ref PacketReader reader)
    {
        ItemIdOrRecipeGroup = reader.ReadInt32();
        Stack = reader.Read7BitEncodedInt();
    }

    public void Serialize(BinaryWriter bw) => BinaryInterop.Write(bw, Serialize);

    public void Deserialize(BinaryReader br) => BinaryInterop.Read(br, Deserialize);
}
