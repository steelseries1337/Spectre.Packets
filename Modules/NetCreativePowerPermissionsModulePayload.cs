namespace Spectre.Packets.Modules;

/// <summary>Who may use a journey mode power.</summary>
public sealed class NetCreativePowerPermissionsModulePayload : NetModulePayloadBase
{
    public override ushort ModuleId => (ushort)NetModuleIds.CreativePowerPermissions;

    public CreativePowerPermissionsAction Action { get; set; }
    public ushort PowerId { get; set; }

    /// <summary>0 locked, 1 host only, 2 everyone.</summary>
    public byte PermissionLevel { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte((byte)Action);
        writer.WriteUInt16(PowerId);
        writer.WriteByte(PermissionLevel);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        Action = (CreativePowerPermissionsAction)reader.ReadByte();
        PowerId = reader.ReadUInt16();
        PermissionLevel = reader.ReadByte();
    }

    public override string ToString()
        => $"CreativePowerPermissions(Action={Action}, PowerId={PowerId}, Level={PermissionLevel})";
}
