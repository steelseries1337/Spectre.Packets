namespace Spectre.Packets;

/// <summary>Without it a packet gets the id of <see cref="IPacket.Id"/> and <see cref="PacketDirection.Both"/>.</summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class PacketAttribute : Attribute
{
    public PacketAttribute(byte id, PacketDirection direction = PacketDirection.Both)
    {
        Id = id;
        Direction = direction;
    }

    public byte Id { get; }

    public PacketDirection Direction { get; }
}
