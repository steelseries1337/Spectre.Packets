using Spectre.Packets.Types;

namespace Spectre.Packets.Projectile;

/// <summary>The state of a projectile. The server ignores hostile types and keys of other players.</summary>
[Packet((byte)PacketTypes.ProjectileNew, PacketDirection.Both)]
public sealed class ProjectileUpdate : PacketBase
{
    public override byte Id => (byte)PacketTypes.ProjectileNew;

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

    public float PositionX { get; set; }
    public float PositionY { get; set; }
    public float VelocityX { get; set; }
    public float VelocityY { get; set; }
    public short Type { get; set; }

    public bool HasAi0 { get; set; }
    public bool HasAi1 { get; set; }
    public bool HasFlags2 { get; set; }
    public bool HasBannerId { get; set; }
    public bool HasDamage { get; set; }
    public bool HasKnockback { get; set; }
    public bool HasOriginalDamage { get; set; }

    /// <summary>Until protocol 324. <see cref="SerializeLegacy"/> writes it, newer layouts do not have it.</summary>
    public bool HasProjUUID { get; set; }

    public bool HasAi2 { get; set; }

    /// <summary>
    /// Changes only a projectile the client already has, its own too.
    /// Fields left out become zero. Since 1.4.6.2.
    /// </summary>
    public bool UpdateExisting { get; set; }

    /// <summary>
    /// From the server: create it as your own. The client picks a key and sends the packet back
    /// with this set. The server ignores it from clients. Since 1.4.6.2.
    /// </summary>
    public bool SpawnRequest { get; set; }

    public float Ai0 { get; set; }
    public float Ai1 { get; set; }
    public float Ai2 { get; set; }
    public ushort BannerId { get; set; }
    public short Damage { get; set; }
    public float Knockback { get; set; }
    public short OriginalDamage { get; set; }

    /// <summary>Until protocol 324, only with <see cref="HasProjUUID"/>.</summary>
    public short ProjUUID { get; set; } = -1;

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteUInt32(Key.Value);
        WriteMotion(ref writer);
        writer.WriteInt16(Type);
        WriteOptionalFields(ref writer, withUuid: false);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        Key = new ProjectileKey(reader.ReadUInt32());
        ReadMotion(ref reader);
        Type = reader.ReadInt16();
        ReadOptionalFields(ref reader, withUuid: false);
    }

    /// <summary>
    /// Writes the layout of protocols 315 to 324: identity first, owner before the type,
    /// and an optional UUID.
    /// </summary>
    public void SerializeLegacy(ref PacketWriter writer)
    {
        writer.WriteInt16(Identity);
        WriteMotion(ref writer);
        writer.WriteByte(Owner);
        writer.WriteInt16(Type);
        WriteOptionalFields(ref writer, withUuid: true);
    }

    /// <summary>Reads the layout of protocols 315 to 324, the generation of <see cref="Key"/> becomes 0.</summary>
    public void DeserializeLegacy(ref PacketReader reader)
    {
        short identity = reader.ReadInt16();
        ReadMotion(ref reader);
        byte owner = reader.ReadByte();
        Key = new ProjectileKey(owner, identity, 0);
        Type = reader.ReadInt16();
        ReadOptionalFields(ref reader, withUuid: true);
    }

    public override void Reset()
    {
        Key = default;

        PositionX = 0f;
        PositionY = 0f;
        VelocityX = 0f;
        VelocityY = 0f;
        Type = 0;

        HasAi0 = false;
        HasAi1 = false;
        HasFlags2 = false;
        HasBannerId = false;
        HasDamage = false;
        HasKnockback = false;
        HasOriginalDamage = false;
        HasProjUUID = false;
        HasAi2 = false;
        UpdateExisting = false;
        SpawnRequest = false;

        Ai0 = 0f;
        Ai1 = 0f;
        Ai2 = 0f;
        BannerId = 0;
        Damage = 0;
        Knockback = 0f;
        OriginalDamage = 0;
        ProjUUID = -1;
    }

    private void WriteMotion(ref PacketWriter writer)
    {
        writer.WriteSingle(PositionX);
        writer.WriteSingle(PositionY);
        writer.WriteSingle(VelocityX);
        writer.WriteSingle(VelocityY);
    }

    private void ReadMotion(ref PacketReader reader)
    {
        PositionX = reader.ReadSingle();
        PositionY = reader.ReadSingle();
        VelocityX = reader.ReadSingle();
        VelocityY = reader.ReadSingle();
    }

    private void WriteOptionalFields(ref PacketWriter writer, bool withUuid)
    {
        bool writesFlags2 = HasFlags2 || HasAi2 || UpdateExisting || SpawnRequest;
        bool writesUuid = withUuid && HasProjUUID;

        BitsByte flags1 = 0;
        flags1[0] = HasAi0;
        flags1[1] = HasAi1;
        flags1[2] = writesFlags2;
        flags1[3] = HasBannerId;
        flags1[4] = HasDamage;
        flags1[5] = HasKnockback;
        flags1[6] = HasOriginalDamage;
        flags1[7] = writesUuid;
        flags1.Write(ref writer);

        if (writesFlags2)
        {
            BitsByte flags2 = 0;
            flags2[0] = HasAi2;
            flags2[1] = UpdateExisting;
            flags2[2] = SpawnRequest;
            flags2.Write(ref writer);
        }

        if (HasAi0)
            writer.WriteSingle(Ai0);

        if (HasAi1)
            writer.WriteSingle(Ai1);

        if (HasBannerId)
            writer.WriteUInt16(BannerId);

        if (HasDamage)
            writer.WriteInt16(Damage);

        if (HasKnockback)
            writer.WriteSingle(Knockback);

        if (HasOriginalDamage)
            writer.WriteInt16(OriginalDamage);

        if (writesUuid)
            writer.WriteInt16(ProjUUID);

        if (HasAi2)
            writer.WriteSingle(Ai2);
    }

    private void ReadOptionalFields(ref PacketReader reader, bool withUuid)
    {
        BitsByte flags1 = BitsByte.Read(ref reader);
        HasAi0 = flags1[0];
        HasAi1 = flags1[1];
        HasFlags2 = flags1[2];
        HasBannerId = flags1[3];
        HasDamage = flags1[4];
        HasKnockback = flags1[5];
        HasOriginalDamage = flags1[6];
        HasProjUUID = withUuid && flags1[7];

        BitsByte flags2 = HasFlags2 ? BitsByte.Read(ref reader) : default;
        HasAi2 = flags2[0];
        UpdateExisting = flags2[1];
        SpawnRequest = flags2[2];

        Ai0 = HasAi0 ? reader.ReadSingle() : 0f;
        Ai1 = HasAi1 ? reader.ReadSingle() : 0f;
        BannerId = HasBannerId ? reader.ReadUInt16() : (ushort)0;
        Damage = HasDamage ? reader.ReadInt16() : (short)0;
        Knockback = HasKnockback ? reader.ReadSingle() : 0f;
        OriginalDamage = HasOriginalDamage ? reader.ReadInt16() : (short)0;
        ProjUUID = HasProjUUID ? reader.ReadInt16() : (short)-1;
        Ai2 = HasAi2 ? reader.ReadSingle() : 0f;
    }
}
