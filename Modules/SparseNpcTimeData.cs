using Spectre.Packets.Internal;

namespace Spectre.Packets.Modules;

public sealed class SparseNpcTimeData
{
    public byte NpcIndex { get; set; }
    public int TimeLeft { get; set; }

    public void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(NpcIndex);
        writer.WriteInt32(TimeLeft);
    }

    public void Deserialize(ref PacketReader reader)
    {
        NpcIndex = reader.ReadByte();
        TimeLeft = reader.ReadInt32();
    }

    public void Serialize(BinaryWriter bw) => BinaryInterop.Write(bw, Serialize);

    public void Deserialize(BinaryReader br) => BinaryInterop.Read(br, Deserialize);
}
