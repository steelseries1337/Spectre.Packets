namespace Spectre.Packets.Types;

public readonly record struct SlotRange(int Start, int Count)
{
    public int EndExclusive => checked(Start + Count);

    public bool Contains(int slot) => slot >= Start && slot < EndExclusive;

    public IEnumerable<int> Enumerate()
    {
        for (int i = 0; i < Count; i++)
            yield return Start + i;
    }

    public override string ToString() => $"[{Start}..{EndExclusive})";
}
