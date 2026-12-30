namespace Spectre.Packets.World;

/// <summary>Removes everything of the Old One's Army.</summary>
[Packet((byte)PacketTypes.CrystalInvasionWipeAll, PacketDirection.ServerToClient)]
public sealed class CrystalInvasionWipeAll : EmptyPacketBase
{
    public override byte Id => (byte)PacketTypes.CrystalInvasionWipeAll;
}
