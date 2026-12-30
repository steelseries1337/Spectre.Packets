using Spectre.Packets.Internal;

namespace Spectre.Packets.Types;

/// <summary>The projectile that stands for an open piggy bank or void bag. All zero for none.</summary>
public sealed class TrackedProjectileReferenceData
{
    public ProjectileKey Key { get; set; }
    public short ProjectileType { get; set; }

    public bool IsTrackingSomething => ProjectileType != 0;

    public void Serialize(BinaryWriter writer) => BinaryInterop.Write(writer, Serialize);

    public void Serialize(ref PacketWriter writer)
    {
        writer.WriteUInt32(Key.Value);
        writer.WriteInt16(ProjectileType);
    }

    public void Deserialize(BinaryReader reader) => BinaryInterop.Read(reader, Deserialize);

    public void Deserialize(ref PacketReader reader)
    {
        Key = new ProjectileKey(reader.ReadUInt32());
        ProjectileType = reader.ReadInt16();
    }

    public void Reset()
    {
        Key = default;
        ProjectileType = 0;
    }
}
