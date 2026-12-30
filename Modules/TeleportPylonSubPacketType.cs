namespace Spectre.Packets.Modules;

/// <summary>0 and 1 are sent by the server, 2 by a client.</summary>
public enum TeleportPylonSubPacketType : byte
{
    PylonWasAdded = 0,
    PylonWasRemoved = 1,
    PlayerRequestsTeleport = 2
}
