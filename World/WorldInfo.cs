using Spectre.Packets.Types;

namespace Spectre.Packets.World;

/// <summary>
/// Set <see cref="Protocol"/> on a packet you build yourself: an instance that was read keeps the one it came with.
/// </summary>
[Packet((byte)PacketTypes.WorldInfo, PacketDirection.ServerToClient)]
public class WorldInfo : PacketBase
{
    private const int TreeBackgroundCount = 13;
    private const int TreeXCount = 3;
    private const int TreeStyleCount = 4;
    private const int CaveBackXCount = 3;
    private const int CaveBackStyleCount = 4;
    private const int TreeTopVariationCount = 13;

    // Ten bytes of event flags, then everything from the sundial to the sandstorm severity.
    private const int LengthAfterRainWithoutSkyblock = 39;

    /// <summary>Value of <see cref="Protocol"/> when the end of the packet had no known layout.</summary>
    public const int UnknownProtocol = 0;

    public override byte Id => (byte)PacketTypes.WorldInfo;

    public int Time { get; set; }
    public bool DayTime { get; set; }
    public bool BloodMoon { get; set; }
    public bool Eclipse { get; set; }
    public byte MoonPhase { get; set; }
    public short MaxTilesX { get; set; }
    public short MaxTilesY { get; set; }
    public short SpawnTileX { get; set; }
    public short SpawnTileY { get; set; }
    public short WorldSurface { get; set; }
    public short RockLayer { get; set; }
    public int WorldId { get; set; }
    public string WorldName { get; set; } = string.Empty;
    public byte GameMode { get; set; }
    public byte[] WorldUniqueId { get; set; } = new byte[16];
    public ulong WorldGeneratorVersion { get; set; }
    public byte MoonType { get; set; }
    public byte[] TreeBg { get; set; } = new byte[TreeBackgroundCount];
    public byte IceBackStyle { get; set; }
    public byte JungleBackStyle { get; set; }
    public byte HellBackStyle { get; set; }
    public float WindSpeedTarget { get; set; }
    public byte NumClouds { get; set; }
    public int[] TreeX { get; set; } = new int[TreeXCount];
    public byte[] TreeStyle { get; set; } = new byte[TreeStyleCount];
    public int[] CaveBackX { get; set; } = new int[CaveBackXCount];
    public byte[] CaveBackStyle { get; set; } = new byte[CaveBackStyleCount];
    public byte[] TreeTopData { get; set; } = new byte[TreeTopVariationCount];
    public float MaxRaining { get; set; }

    public BitsByte EventFlags1 { get; set; }
    public BitsByte EventFlags2 { get; set; }
    public BitsByte EventFlags3 { get; set; }
    public BitsByte EventFlags4 { get; set; }
    public BitsByte EventFlags5 { get; set; }
    public BitsByte EventFlags6 { get; set; }
    public BitsByte EventFlags7 { get; set; }
    public BitsByte EventFlags8 { get; set; }
    public BitsByte EventFlags9 { get; set; }
    public BitsByte EventFlags10 { get; set; }
    public BitsByte SkyblockFlags { get; set; }

    /// <summary>False only for packets that end before <see cref="SkyblockFlags"/>, from versions older than 1.4.5.</summary>
    public bool HasSkyblockFlags { get; set; } = true;

    public bool SkyblockLowTiles
    {
        get => SkyblockFlags[0];
        set => SkyblockFlags = SkyblockFlags.With(0, value);
    }

    /// <summary>Read by clients since protocol 325.</summary>
    public bool ForceHalloweenForever
    {
        get => SkyblockFlags[1];
        set => SkyblockFlags = SkyblockFlags.With(1, value);
    }

    /// <summary>Read by clients since protocol 325.</summary>
    public bool ForceXMasForever
    {
        get => SkyblockFlags[2];
        set => SkyblockFlags = SkyblockFlags.With(2, value);
    }

    /// <summary>Read by clients since protocol 325.</summary>
    public bool MoreLightningSeed
    {
        get => SkyblockFlags[3];
        set => SkyblockFlags = SkyblockFlags.With(3, value);
    }

    /// <summary>Read by clients since protocol 325.</summary>
    public bool NoLightningSeed
    {
        get => SkyblockFlags[4];
        set => SkyblockFlags = SkyblockFlags.With(4, value);
    }

    /// <summary>Read by clients since protocol 329.</summary>
    public bool NoSpidersSeed
    {
        get => SkyblockFlags[5];
        set => SkyblockFlags = SkyblockFlags.With(5, value);
    }

    public byte SundialCooldown { get; set; }
    public byte MoondialCooldown { get; set; }
    public short OreTierCopper { get; set; }
    public short OreTierIron { get; set; }
    public short OreTierSilver { get; set; }
    public short OreTierGold { get; set; }
    public short OreTierCobalt { get; set; }
    public short OreTierMythril { get; set; }
    public short OreTierAdamantite { get; set; }
    public sbyte InvasionType { get; set; }
    public ulong LobbyId { get; set; }
    public float SandstormSeverity { get; set; }
    public ExtraSpawnPointData[] ExtraSpawnPoints { get; set; } = [];

    /// <summary>On the wire since protocol 326.</summary>
    public short DungeonX { get; set; }

    /// <summary>On the wire since protocol 326.</summary>
    public short DungeonY { get; set; }

    /// <summary>
    /// Decides whether the dungeon position is written. A 326 or newer client that does not get it reads garbage instead.
    /// Reading sets it to 326 or 325 by the layout found: a 329 packet looks the same as a 326 one.
    /// </summary>
    public int Protocol { get; set; } = ProtocolVersions.Current;

    /// <summary>
    /// The end of the packet as it came, when its layout is not known.
    /// Written instead of the spawn points and the dungeon.
    /// </summary>
    public byte[] TailData { get; set; } = [];

    public bool HardMode => EventFlags1[4];
    public bool ServerSideCharacter => EventFlags1[6];
    public bool Crimson => EventFlags2[5];

    public override void Serialize(ref PacketWriter writer)
    {
        writer.WriteInt32(Time);

        BitsByte timeFlags = 0;
        timeFlags[0] = DayTime;
        timeFlags[1] = BloodMoon;
        timeFlags[2] = Eclipse;
        timeFlags.Write(ref writer);

        writer.WriteByte(MoonPhase);
        writer.WriteInt16(MaxTilesX);
        writer.WriteInt16(MaxTilesY);
        writer.WriteInt16(SpawnTileX);
        writer.WriteInt16(SpawnTileY);
        writer.WriteInt16(WorldSurface);
        writer.WriteInt16(RockLayer);
        writer.WriteInt32(WorldId);
        writer.WriteString(WorldName);
        writer.WriteByte(GameMode);
        WriteFixedBytes(ref writer, WorldUniqueId, 16);
        writer.WriteUInt64(WorldGeneratorVersion);
        writer.WriteByte(MoonType);

        WriteFixedBytes(ref writer, TreeBg, TreeBackgroundCount);

        writer.WriteByte(IceBackStyle);
        writer.WriteByte(JungleBackStyle);
        writer.WriteByte(HellBackStyle);
        writer.WriteSingle(WindSpeedTarget);
        writer.WriteByte(NumClouds);

        WriteFixedInts(ref writer, TreeX, TreeXCount);
        WriteFixedBytes(ref writer, TreeStyle, TreeStyleCount);
        WriteFixedInts(ref writer, CaveBackX, CaveBackXCount);
        WriteFixedBytes(ref writer, CaveBackStyle, CaveBackStyleCount);

        WriteFixedBytes(ref writer, TreeTopData, TreeTopVariationCount);
        writer.WriteSingle(MaxRaining);

        EventFlags1.Write(ref writer);
        EventFlags2.Write(ref writer);
        EventFlags3.Write(ref writer);
        EventFlags4.Write(ref writer);
        EventFlags5.Write(ref writer);
        EventFlags6.Write(ref writer);
        EventFlags7.Write(ref writer);
        EventFlags8.Write(ref writer);
        EventFlags9.Write(ref writer);
        EventFlags10.Write(ref writer);
        if (HasSkyblockFlags)
            SkyblockFlags.Write(ref writer);

        writer.WriteByte(SundialCooldown);
        writer.WriteByte(MoondialCooldown);
        writer.WriteInt16(OreTierCopper);
        writer.WriteInt16(OreTierIron);
        writer.WriteInt16(OreTierSilver);
        writer.WriteInt16(OreTierGold);
        writer.WriteInt16(OreTierCobalt);
        writer.WriteInt16(OreTierMythril);
        writer.WriteInt16(OreTierAdamantite);
        writer.WriteSByte(InvasionType);
        writer.WriteUInt64(LobbyId);
        writer.WriteSingle(SandstormSeverity);

        WriteTail(ref writer);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        Time = reader.ReadInt32();

        BitsByte timeFlags = BitsByte.Read(ref reader);
        DayTime = timeFlags[0];
        BloodMoon = timeFlags[1];
        Eclipse = timeFlags[2];

        MoonPhase = reader.ReadByte();
        MaxTilesX = reader.ReadInt16();
        MaxTilesY = reader.ReadInt16();
        SpawnTileX = reader.ReadInt16();
        SpawnTileY = reader.ReadInt16();
        WorldSurface = reader.ReadInt16();
        RockLayer = reader.ReadInt16();
        WorldId = reader.ReadInt32();
        WorldName = reader.ReadString();
        GameMode = reader.ReadByte();
        WorldUniqueId = reader.ReadBytesToArray(16);
        WorldGeneratorVersion = reader.ReadUInt64();
        MoonType = reader.ReadByte();

        TreeBg = reader.ReadBytesToArray(TreeBackgroundCount);

        IceBackStyle = reader.ReadByte();
        JungleBackStyle = reader.ReadByte();
        HellBackStyle = reader.ReadByte();
        WindSpeedTarget = reader.ReadSingle();
        NumClouds = reader.ReadByte();

        TreeX = ReadFixedInts(ref reader, TreeXCount);
        TreeStyle = reader.ReadBytesToArray(TreeStyleCount);
        CaveBackX = ReadFixedInts(ref reader, CaveBackXCount);
        CaveBackStyle = reader.ReadBytesToArray(CaveBackStyleCount);

        TreeTopData = reader.ReadBytesToArray(TreeTopVariationCount);
        MaxRaining = reader.ReadSingle();

        HasSkyblockFlags = reader.RemainingCount > LengthAfterRainWithoutSkyblock;
        EventFlags1 = BitsByte.Read(ref reader);
        EventFlags2 = BitsByte.Read(ref reader);
        EventFlags3 = BitsByte.Read(ref reader);
        EventFlags4 = BitsByte.Read(ref reader);
        EventFlags5 = BitsByte.Read(ref reader);
        EventFlags6 = BitsByte.Read(ref reader);
        EventFlags7 = BitsByte.Read(ref reader);
        EventFlags8 = BitsByte.Read(ref reader);
        EventFlags9 = BitsByte.Read(ref reader);
        EventFlags10 = BitsByte.Read(ref reader);
        SkyblockFlags = HasSkyblockFlags ? BitsByte.Read(ref reader) : default;

        SundialCooldown = reader.ReadByte();
        MoondialCooldown = reader.ReadByte();
        OreTierCopper = reader.ReadInt16();
        OreTierIron = reader.ReadInt16();
        OreTierSilver = reader.ReadInt16();
        OreTierGold = reader.ReadInt16();
        OreTierCobalt = reader.ReadInt16();
        OreTierMythril = reader.ReadInt16();
        OreTierAdamantite = reader.ReadInt16();
        InvasionType = reader.ReadSByte();
        LobbyId = reader.ReadUInt64();
        SandstormSeverity = reader.ReadSingle();

        ReadTail(ref reader);
    }

    private void WriteTail(ref PacketWriter writer)
    {
        if (TailData.Length > 0)
        {
            writer.WriteBytes(TailData);
            return;
        }

        int count = Math.Min(ExtraSpawnPoints.Length, byte.MaxValue);
        writer.WriteByte((byte)count);
        for (int i = 0; i < count; i++)
            ExtraSpawnPoints[i].Serialize(ref writer);

        if (Protocol >= ProtocolVersions.V1458)
        {
            writer.WriteInt16(DungeonX);
            writer.WriteInt16(DungeonY);
        }
    }

    private void ReadTail(ref PacketReader reader)
    {
        // The spawn point count comes first in both layouts, so the length tells whether the dungeon follows.
        ReadOnlySpan<byte> tail = reader.RemainingSpan;
        int spawnPoints = tail.IsEmpty ? 0 : tail[0];
        int lengthWithoutDungeon = sizeof(byte) + spawnPoints * 2 * sizeof(short);
        bool hasDungeon = tail.Length == lengthWithoutDungeon + 2 * sizeof(short);

        if (!hasDungeon && tail.Length != lengthWithoutDungeon)
        {
            TailData = reader.ReadRemainingBytes();
            ExtraSpawnPoints = [];
            DungeonX = 0;
            DungeonY = 0;
            Protocol = UnknownProtocol;
            return;
        }

        reader.ReadByte();
        TailData = [];
        ExtraSpawnPoints = new ExtraSpawnPointData[spawnPoints];
        for (int i = 0; i < spawnPoints; i++)
        {
            ExtraSpawnPoints[i] = new ExtraSpawnPointData();
            ExtraSpawnPoints[i].Deserialize(ref reader);
        }

        DungeonX = hasDungeon ? reader.ReadInt16() : (short)0;
        DungeonY = hasDungeon ? reader.ReadInt16() : (short)0;
        Protocol = hasDungeon ? ProtocolVersions.V1458 : ProtocolVersions.V1457;
    }

    private static void WriteFixedBytes(ref PacketWriter writer, byte[]? values, int count)
    {
        int writeCount = values is null ? 0 : Math.Min(values.Length, count);
        if (writeCount > 0)
            writer.WriteBytes(values.AsSpan(0, writeCount));

        for (int i = writeCount; i < count; i++)
            writer.WriteByte(0);
    }

    private static void WriteFixedInts(ref PacketWriter writer, int[]? values, int count)
    {
        for (int i = 0; i < count; i++)
        {
            int value = values is not null && i < values.Length ? values[i] : 0;
            writer.WriteInt32(value);
        }
    }

    private static int[] ReadFixedInts(ref PacketReader reader, int count)
    {
        int[] values = new int[count];
        for (int i = 0; i < count; i++)
            values[i] = reader.ReadInt32();
        return values;
    }
}
