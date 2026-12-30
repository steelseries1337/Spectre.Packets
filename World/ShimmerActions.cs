namespace Spectre.Packets.World;

/// <summary>A shimmer effect, or coins thrown into shimmer that give coin luck.</summary>
[Packet((byte)PacketTypes.ShimmerActions, PacketDirection.ServerToClient)]
public sealed class ShimmerActions : PacketBase
{
    public override byte Id => (byte)PacketTypes.ShimmerActions;

    /// <summary>0 item effect, 1 coin luck.</summary>
    public byte Action { get; set; }

    /// <summary>In pixels.</summary>
    public float X { get; set; }
    public float Y { get; set; }
    public int CoinAmount { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte(Action);
        writer.WriteSingle(X);
        writer.WriteSingle(Y);

        if (Action == 1)
            writer.WriteInt32(CoinAmount);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        Action = reader.ReadByte();
        X = reader.ReadSingle();
        Y = reader.ReadSingle();
        CoinAmount = Action == 1 && !reader.End ? reader.ReadInt32() : 0;
    }
}
