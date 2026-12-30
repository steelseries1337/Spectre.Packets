namespace Spectre.Packets.Types;

public struct BitsByte
{
    public byte Value;

    public BitsByte(byte value)
    {
        Value = value;
    }

    public bool this[int index]
    {
        readonly get => (Value & Mask(index)) != 0;
        set => this = With(index, value);
    }

    public readonly BitsByte With(int index, bool value)
        => new((byte)(value ? Value | Mask(index) : Value & ~Mask(index)));

    public readonly void Write(BinaryWriter bw) => bw.Write(Value);

    public readonly void Write(ref PacketWriter writer) => writer.WriteByte(Value);

    public static BitsByte Read(BinaryReader br) => new(br.ReadByte());

    public static BitsByte Read(ref PacketReader reader) => new(reader.ReadByte());

    public static implicit operator byte(BitsByte b) => b.Value;

    public static implicit operator BitsByte(byte b) => new(b);

    public override readonly string ToString() => Convert.ToString(Value, 2).PadLeft(8, '0');

    private static int Mask(int index)
    {
        if ((uint)index > 7)
            throw new ArgumentOutOfRangeException(nameof(index), "BitsByte index must be in range [0..7].");

        return 1 << index;
    }
}
