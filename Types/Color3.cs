namespace Spectre.Packets.Types;

public struct Color3
{
    public byte R;
    public byte G;
    public byte B;

    public Color3(byte r, byte g, byte b)
    {
        R = r;
        G = g;
        B = b;
    }

    public readonly void Write(BinaryWriter bw)
    {
        bw.Write(R);
        bw.Write(G);
        bw.Write(B);
    }

    public readonly void Write(ref PacketWriter writer)
    {
        writer.WriteByte(R);
        writer.WriteByte(G);
        writer.WriteByte(B);
    }

    public static Color3 Read(BinaryReader br) => new(br.ReadByte(), br.ReadByte(), br.ReadByte());

    public static Color3 Read(ref PacketReader reader) => new(reader.ReadByte(), reader.ReadByte(), reader.ReadByte());

    public override readonly string ToString() => $"({R}, {G}, {B})";
}
