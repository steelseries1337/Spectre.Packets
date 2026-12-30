namespace Spectre.Packets.Modules;

/// <summary>Banner kill counts and the banners that can be claimed.</summary>
public sealed class NetBannersModulePayload : NetModulePayloadBase
{
    public override ushort ModuleId => (ushort)NetModuleIds.Banners;

    public BannerModuleMessageType MessageType { get; set; }

    /// <summary>For <see cref="BannerModuleMessageType.FullState"/>, one per banner.</summary>
    public int[] KillCounts { get; set; } = [];

    /// <summary>For <see cref="BannerModuleMessageType.FullState"/>, one per banner.</summary>
    public ushort[] ClaimableBannerCounts { get; set; } = [];
    public short BannerId { get; set; }
    public int KillCount { get; set; }
    public ushort ClaimableAmount { get; set; }

    /// <summary>Only in a claim response.</summary>
    public bool Granted { get; set; }

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte((byte)MessageType);
        switch (MessageType)
        {
            case BannerModuleMessageType.FullState:
                writer.WriteInt16(checked((short)KillCounts.Length));
                for (int i = 0; i < KillCounts.Length; i++)
                    writer.WriteInt32(KillCounts[i]);

                writer.WriteInt16(checked((short)ClaimableBannerCounts.Length));
                for (int i = 0; i < ClaimableBannerCounts.Length; i++)
                    writer.WriteUInt16(ClaimableBannerCounts[i]);
                break;

            case BannerModuleMessageType.KillCountUpdate:
                writer.WriteInt16(BannerId);
                writer.WriteInt32(KillCount);
                break;

            case BannerModuleMessageType.ClaimCountUpdate:
            case BannerModuleMessageType.ClaimRequest:
                writer.WriteInt16(BannerId);
                writer.WriteUInt16(ClaimableAmount);
                break;

            case BannerModuleMessageType.ClaimResponse:
                writer.WriteInt16(BannerId);
                writer.WriteUInt16(ClaimableAmount);
                writer.WriteBoolean(Granted);
                break;
        }
    }

    public override void Deserialize(ref PacketReader reader)
    {
        MessageType = (BannerModuleMessageType)reader.ReadByte();
        switch (MessageType)
        {
            case BannerModuleMessageType.FullState:
                KillCounts = ReadInt32Array(ref reader);
                ClaimableBannerCounts = ReadUInt16Array(ref reader);
                break;

            case BannerModuleMessageType.KillCountUpdate:
                BannerId = reader.ReadInt16();
                KillCount = reader.ReadInt32();
                break;

            case BannerModuleMessageType.ClaimCountUpdate:
            case BannerModuleMessageType.ClaimRequest:
                BannerId = reader.ReadInt16();
                ClaimableAmount = reader.ReadUInt16();
                break;

            case BannerModuleMessageType.ClaimResponse:
                BannerId = reader.ReadInt16();
                ClaimableAmount = reader.ReadUInt16();
                Granted = reader.ReadBoolean();
                break;
        }
    }

    public override string ToString() => $"Banners(Type={MessageType})";

    private static int[] ReadInt32Array(ref PacketReader reader)
    {
        int count = reader.ReadInt16();
        if (count < 0)
            throw new InvalidDataException("Negative banner state length.");

        int[] values = new int[count];
        for (int i = 0; i < values.Length; i++)
            values[i] = reader.ReadInt32();

        return values;
    }

    private static ushort[] ReadUInt16Array(ref PacketReader reader)
    {
        int count = reader.ReadInt16();
        if (count < 0)
            throw new InvalidDataException("Negative banner claim state length.");

        ushort[] values = new ushort[count];
        for (int i = 0; i < values.Length; i++)
            values[i] = reader.ReadUInt16();

        return values;
    }
}
