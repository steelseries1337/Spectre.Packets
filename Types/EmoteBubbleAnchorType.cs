namespace Spectre.Packets.Types;

public enum EmoteBubbleAnchorType : byte
{
    Npc = 0,
    Player = 1,
    Projectile = 2,

    /// <summary>No entity, nothing follows. Since protocol 329.</summary>
    None = 3,
}
