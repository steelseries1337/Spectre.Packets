namespace Spectre.Packets.Connection;

/// <summary>The game's platform numbers, sent in <see cref="PlayerPlatformInfo"/>.</summary>
public enum PlayerPlatformType : byte
{
    /// <summary>No platform. Android clients have sent this.</summary>
    MOBILE = 0,
    Stadia = 1,
    XBOX = 2,
    PSN = 3,
    Editor = 4,

    /// <summary>The game calls it Nintendo. Carries the account name.</summary>
    Switch = 5,
    Steam = 6,

    /// <summary>Carries the account name.</summary>
    GameCenter = 7,
    Google = 8,

    /// <summary>What a PC client sends since 1.4.6.2, which added 8 to 11.</summary>
    UnknownPC = 9,
    UnknownMobile = 10,
    UnknownConsole = 11,

    /// <summary>A marker of this library, no game sends it.</summary>
    PC = 233,
}
