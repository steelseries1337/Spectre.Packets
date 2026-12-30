namespace Spectre.Packets.Npc;

/// <summary><paramref name="Time"/> is in ticks.</summary>
public readonly record struct NpcBuffEntry(ushort Type, ushort Time);
