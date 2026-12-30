namespace Spectre.Packets.Types;

/// <summary>One projectile. From the low bit: 8 bits spawner, 10 index, 14 generation. Since protocol 325.</summary>
public readonly struct ProjectileKey : IEquatable<ProjectileKey>
{
    public const int MaxSpawner = 0xFF;

    public const int MaxIndex = 0x3FF;

    public const int MaxGeneration = 0x3FFF;

    private readonly uint _bits;

    public ProjectileKey(uint bits) => _bits = bits;

    public ProjectileKey(int spawner, int index, int generation)
        => _bits = (uint)((spawner & MaxSpawner)
                        | ((index & MaxIndex) << 8)
                        | ((generation & MaxGeneration) << 18));

    /// <summary>The player who spawned and owns it.</summary>
    public int Spawner => (int)(_bits & MaxSpawner);

    /// <summary>Projectile slot of the spawner.</summary>
    public int Index => (int)((_bits >> 8) & MaxIndex);

    /// <summary>Counts how often the slot was reused.</summary>
    public int Generation => (int)((_bits >> 18) & MaxGeneration);

    public uint Value => _bits;

    public ProjectileKey WithGeneration(int generation) => new(Spawner, Index, generation);

    public ProjectileKey WithSpawner(int spawner) => new(spawner, Index, Generation);

    public static implicit operator uint(ProjectileKey key) => key._bits;

    public static implicit operator int(ProjectileKey key) => (int)key._bits;

    public static explicit operator ProjectileKey(uint value) => new(value);

    public static explicit operator ProjectileKey(int value) => new((uint)value);

    public bool Equals(ProjectileKey other) => _bits == other._bits;

    public override bool Equals(object? obj) => obj is ProjectileKey other && Equals(other);

    public override int GetHashCode() => (int)_bits;

    public static bool operator ==(ProjectileKey left, ProjectileKey right) => left._bits == right._bits;

    public static bool operator !=(ProjectileKey left, ProjectileKey right) => left._bits != right._bits;

    public override string ToString() => $"spawner:{Spawner}, index:{Index}, gen:{Generation}";
}
