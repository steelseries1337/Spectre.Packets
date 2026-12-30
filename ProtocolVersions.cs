namespace Spectre.Packets;

/// <summary>The numbers clients send in packet 1, as "Terraria" followed by the number.</summary>
public static class ProtocolVersions
{
    /// <summary>Terraria 1.4.5.0.</summary>
    public const int V1450 = 315;

    /// <summary>Terraria 1.4.5.6.</summary>
    public const int V1456 = 319;

    /// <summary>Terraria 1.4.5.7.</summary>
    public const int V1457 = 325;

    /// <summary>Terraria 1.4.5.8.</summary>
    public const int V1458 = 326;

    /// <summary>Terraria 1.4.6 to 1.4.6.2.</summary>
    public const int V146 = 329;

    /// <summary>
    /// What packets are written for by default. For an older client set <see cref="World.WorldInfo.Protocol"/>
    /// and <see cref="World.EmoteBubble.Protocol"/> to its version.
    /// </summary>
    public const int Current = V146;

    private const string Prefix = "Terraria";

    public const string V1457VersionString = Prefix + "325";

    public const string V1458VersionString = Prefix + "326";

    public const string V146VersionString = Prefix + "329";

    public const string CurrentVersionString = V146VersionString;

    public static string ToVersionString(int protocol) => Prefix + protocol.ToString();

    /// <summary>Returns false for tModLoader, which sends a version string of its own.</summary>
    public static bool TryParse(string? version, out int protocol)
    {
        protocol = 0;

        ReadOnlySpan<char> text = version.AsSpan().Trim();
        if (!text.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase))
            return false;

        ReadOnlySpan<char> digits = text[Prefix.Length..];
        int length = 0;
        while (length < digits.Length && char.IsAsciiDigit(digits[length]))
            length++;

        return length > 0 && int.TryParse(digits[..length], out protocol);
    }

    /// <summary>True for 315 to 324, false for anything older than 1.4.5.</summary>
    public static bool IsPre1457(int protocol) => protocol is >= V1450 and < V1457;

    /// <summary>True for 315 to 325, false for anything older than 1.4.5.</summary>
    public static bool IsPre1458(int protocol) => protocol is >= V1450 and < V1458;

    /// <summary>True for 315 to 328, false for anything older than 1.4.5.</summary>
    public static bool IsPre146(int protocol) => protocol is >= V1450 and < V146;
}
