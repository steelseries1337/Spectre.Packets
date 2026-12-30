using Spectre.Packets.Types;

namespace Spectre.Packets.Projectile;

/// <summary>A projectile dying. The server ignores it when the key belongs to another player.</summary>
[Packet((byte)PacketTypes.ProjectileDestroy, PacketDirection.Both)]
public sealed class ProjectileDestroy : PacketBase
{
    public override byte Id => (byte)PacketTypes.ProjectileDestroy;

    public ProjectileKey Key { get; set; }

    /// <summary>The slot part of <see cref="Key"/>. Until protocol 324 it was the identity field.</summary>
    public short Identity
    {
        get => (short)Key.Index;
        set => Key = new ProjectileKey(Key.Spawner, value, Key.Generation);
    }

    /// <summary>The spawner part of <see cref="Key"/>.</summary>
    public byte Owner
    {
        get => (byte)Key.Spawner;
        set => Key = new ProjectileKey(value, Key.Index, Key.Generation);
    }

    /// <summary>Where it dies. If not finite, it is removed without death effects. Since protocol 325.</summary>
    public float PositionX { get; set; }

    /// <inheritdoc cref="PositionX"/>
    public float PositionY { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteUInt32(Key.Value);
        writer.WriteSingle(PositionX);
        writer.WriteSingle(PositionY);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        Key = new ProjectileKey(reader.ReadUInt32());
        PositionX = reader.ReadSingle();
        PositionY = reader.ReadSingle();
    }

    /// <summary>Writes the layout of protocols 315 to 324: identity and owner.</summary>
    public void SerializeLegacy(ref PacketWriter writer)
    {
        writer.WriteInt16(Identity);
        writer.WriteByte(Owner);
    }

    /// <summary>Reads the layout of protocols 315 to 324, generation and position become zero.</summary>
    public void DeserializeLegacy(ref PacketReader reader)
    {
        short identity = reader.ReadInt16();
        byte owner = reader.ReadByte();
        Key = new ProjectileKey(owner, identity, 0);
        PositionX = 0f;
        PositionY = 0f;
    }
}
