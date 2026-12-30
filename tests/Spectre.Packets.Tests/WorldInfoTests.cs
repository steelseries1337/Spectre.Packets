using Spectre.Packets.Types;
using Spectre.Packets.World;
using Xunit;

namespace Spectre.Packets.Tests;

public sealed class WorldInfoTests
{
    [Theory]
    [InlineData(ProtocolVersions.V1457, 0)]
    [InlineData(ProtocolVersions.V1457, 1)]
    [InlineData(ProtocolVersions.V1457, 8)]
    [InlineData(ProtocolVersions.V1458, 0)]
    [InlineData(ProtocolVersions.V1458, 1)]
    [InlineData(ProtocolVersions.V1458, 8)]
    public void Protocol_IsToldByTheLength(int protocol, int spawnPoints)
    {
        WorldInfo packet = Create(protocol, spawnPoints);
        byte[] payload = Wire.Write(packet);

        WorldInfo parsed = Wire.Read<WorldInfo>(payload);

        Assert.Equal(protocol, parsed.Protocol);
        Assert.Equal(payload, Wire.Write(parsed));
        if (protocol == ProtocolVersions.V1457)
            packet.DungeonX = packet.DungeonY = 0;
        Assert.Equivalent(packet, parsed, strict: true);
    }

    [Fact]
    public void Protocol326_OnlyAddsTheDungeonAtTheEnd()
    {
        byte[] until325 = Wire.Write(Create(ProtocolVersions.V1457, 2));
        byte[] since326 = Wire.Write(Create(ProtocolVersions.V1458, 2));

        Assert.Equal([.. until325, 0x34, 0x12, 0x0D, 0xF0], since326);
    }

    [Fact]
    public void UnknownTail_IsKeptAsItIs()
    {
        byte[] payload = [.. Wire.Write(Create(ProtocolVersions.V1457, 1)), 0xAA, 0xBB];

        WorldInfo parsed = Wire.Read<WorldInfo>(payload);

        Assert.Equal(WorldInfo.UnknownProtocol, parsed.Protocol);
        Assert.Empty(parsed.ExtraSpawnPoints);
        Assert.Equal(1 + 4 + 2, parsed.TailData.Length);
        Assert.Equal(payload, Wire.Write(parsed));
    }

    [Fact]
    public void FourUnknownBytesAfterA325Packet_AreTakenForTheDungeon()
    {
        byte[] payload = [.. Wire.Write(Create(ProtocolVersions.V1457, 2)), 1, 2, 3, 4];

        WorldInfo parsed = Wire.Read<WorldInfo>(payload);

        Assert.Equal(ProtocolVersions.V1458, parsed.Protocol);
        Assert.Equal(0x0201, parsed.DungeonX);
        Assert.Equal(0x0403, parsed.DungeonY);
        Assert.Equal(payload, Wire.Write(parsed));
    }

    [Fact]
    public void SeedFlags_AreBitsOfTheLastFlagsByte()
    {
        Assert.Equal(0b10_0000, (byte)new WorldInfo { NoSpidersSeed = true }.SkyblockFlags);
        Assert.False(new WorldInfo { NoSpidersSeed = true }.NoLightningSeed);
    }

    private static WorldInfo Create(int protocol, int spawnPoints)
    {
        WorldInfo packet = SamplePackets.WorldInfo();
        packet.Protocol = protocol;
        packet.WorldName = "Спектр";
        packet.DungeonX = 0x1234;
        packet.DungeonY = unchecked((short)0xF00D);
        packet.ExtraSpawnPoints = [.. Enumerable.Range(0, spawnPoints).Select(i => new ExtraSpawnPointData
        {
            TileX = (short)(100 + i),
            TileY = (short)(200 + i)
        })];
        return packet;
    }
}
