using Spectre.Packets.Types;

namespace Spectre.Packets.Player;

/// <summary>The projectiles that hold a player's open Flying Piggy Bank and Void Lens.</summary>
[Packet((byte)PacketTypes.SyncProjectileTrackers, PacketDirection.Both)]
public sealed class SyncProjectileTrackers : PacketBase
{
    public override byte Id => (byte)PacketTypes.SyncProjectileTrackers;

    public byte PlayerSlot { get; set; }
    public TrackedProjectileReferenceData PiggyBankProjectile { get; } = new();
    public TrackedProjectileReferenceData VoidLensChestProjectile { get; } = new();

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(PlayerSlot);
        PiggyBankProjectile.Serialize(ref writer);
        VoidLensChestProjectile.Serialize(ref writer);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        PlayerSlot = reader.ReadByte();
        PiggyBankProjectile.Deserialize(ref reader);
        VoidLensChestProjectile.Deserialize(ref reader);
    }

    public override void Reset()
    {
        PlayerSlot = 0;
        PiggyBankProjectile.Reset();
        VoidLensChestProjectile.Reset();
    }
}
