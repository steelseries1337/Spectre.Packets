namespace Spectre.Packets.World;

/// <summary>Visual effects of a tree or a fairy.</summary>
[Packet((byte)PacketTypes.TreeGrowFX, PacketDirection.Both)]
public sealed class TreeGrowFX : PacketBase
{
    public override byte Id => (byte)PacketTypes.TreeGrowFX;

    /// <summary>1 tree effect, 2 fairy sparkle.</summary>
    public byte Action { get; set; }

    /// <summary>Tree: tile X. Fairy: pixel X.</summary>
    public int Value1 { get; set; }

    /// <summary>Tree: tile Y. Fairy: pixel Y.</summary>
    public int Value2 { get; set; }

    /// <summary>Tree height.</summary>
    public byte Value3 { get; set; }

    /// <summary>Tree: gore of the leaves. Fairy: which fairy.</summary>
    public short Value4 { get; set; }

    /// <summary>The tree was hit.</summary>
    public bool Flag { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(Action);
        writer.WriteInt32(Value1);
        writer.WriteInt32(Value2);
        writer.WriteByte(Value3);
        writer.WriteInt16(Value4);
        writer.WriteBoolean(Flag);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        Action = reader.ReadByte();
        Value1 = reader.ReadInt32();
        Value2 = reader.ReadInt32();
        Value3 = reader.ReadByte();
        Value4 = reader.ReadInt16();
        Flag = reader.ReadByte() == 1;
    }
}
