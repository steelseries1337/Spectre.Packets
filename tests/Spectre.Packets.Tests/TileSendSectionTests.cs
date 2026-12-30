using System.IO.Compression;
using Spectre.Packets.Connection;
using Spectre.Packets.Types;
using Xunit;

namespace Spectre.Packets.Tests;

public sealed class TileSendSectionTests
{
    private static readonly TileSectionCellData Stone = new() { IsActive = true, TileType = 1, FrameX = -1, FrameY = -1 };

    [Fact]
    public void RoundTrip_KeepsTilesAndObjects()
    {
        TileSendSection section = MixedSection();

        TileSendSection parsed = Wire.RoundTrip(section);

        Assert.Equal((400, 500, 6, 5), (parsed.StartX, parsed.StartY, parsed.Width, parsed.Height));
        Assert.Equal(section.Tiles, parsed.Tiles);
        Assert.Equivalent(section.Chests, parsed.Chests, strict: true);
        Assert.Equivalent(section.Signs, parsed.Signs, strict: true);

        TileSectionTileEntityEntry entity = Assert.Single(parsed.TileEntities);
        Assert.Equal(31, entity.EntityId);
        var dummy = Assert.IsType<TrainingDummyTileEntitySectionData>(entity.Data);
        Assert.Equal((402, 500, 77), (dummy.TileX, dummy.TileY, dummy.NpcIndex));
    }

    [Theory]
    [InlineData(21)]
    [InlineData(467)]
    public void Write_ChestOnItsTopLeftTile_KeepsTheName(ushort tileType)
    {
        var section = new TileSendSection
        {
            StartX = 100,
            StartY = 200,
            Width = 2,
            Height = 1,
            Tiles =
            [
                new TileSectionCellData { IsActive = true, TileType = tileType, FrameX = 36, FrameY = 0 },
                new TileSectionCellData { IsActive = true, TileType = tileType, FrameX = 54, FrameY = 0 }
            ],
            Chests = [new TileSectionChestData { ChestId = 5, TileX = 100, TileY = 200, Name = "Ores" }]
        };

        TileSectionChestData chest = Assert.Single(Wire.RoundTrip(section).Chests);

        Assert.Equal(5, chest.ChestId);
        Assert.Equal("Ores", chest.Name);
    }

    // A run stores how often the tile repeats in a byte, from 256 on in a short, and is split after 32,767.
    [Theory]
    [InlineData(256, 1)]
    [InlineData(257, 1)]
    [InlineData(300, 200)]
    public void Write_EqualTiles_KeepsAllOfThem(short width, short height)
    {
        var section = new TileSendSection { Width = width, Height = height, Tiles = new TileSectionCellData[width * height] };
        Array.Fill(section.Tiles, Stone);

        Assert.Equal(section.Tiles, Wire.RoundTrip(section).Tiles);
    }

    [Fact]
    public void Write_TilesThatAreNeverBatched_KeepsAllOfThem()
    {
        var sensor = new TileSectionCellData { IsActive = true, TileType = 423, FrameX = 0, FrameY = 0 };
        var section = new TileSendSection { Width = 4, Height = 1, Tiles = [sensor, sensor, sensor, sensor] };

        Assert.Equal(section.Tiles, Wire.RoundTrip(section).Tiles);
    }

    // A tile missing from the frame table shifts everything after it, the signs first.
    [Theory]
    [InlineData(435)]
    [InlineData(439)]
    [InlineData(647)]
    [InlineData(652)]
    [InlineData(693)]
    [InlineData(694)]
    [InlineData(706)]
    public void Read_TileWithAFrame_FindsTheSignAfterIt(ushort tileType)
    {
        const string text = "Длинная табличка: больше 127 байт, поэтому длина строки занимает два байта, а не один.";

        TileSendSection parsed = Wire.Read<TileSendSection>(SectionWithASign(tileType, text));

        TileSectionCellData tile = Assert.Single(parsed.Tiles);
        Assert.Equal((tileType, 18, 36), (tile.TileType, tile.FrameX, tile.FrameY));
        Assert.Equal(text, Assert.Single(parsed.Signs).Text);
    }

    private static byte[] SectionWithASign(ushort tileType, string text)
    {
        using var output = new MemoryStream();
        using (var deflate = new DeflateStream(output, CompressionMode.Compress))
        using (var writer = new BinaryWriter(deflate))
        {
            writer.Write(2200);
            writer.Write(300);
            writer.Write((short)1);
            writer.Write((short)1);

            writer.Write((byte)0x22); // a tile with a two-byte type
            writer.Write(tileType);
            writer.Write((short)18);
            writer.Write((short)36);

            writer.Write((short)0); // chests
            writer.Write((short)1); // signs
            writer.Write((short)7);
            writer.Write((short)2200);
            writer.Write((short)300);
            writer.Write(text);
            writer.Write((short)0); // tile entities
        }

        return output.ToArray();
    }

    private static TileSendSection MixedSection()
    {
        var tiles = new TileSectionCellData[30];

        tiles[0] = new TileSectionCellData
        {
            IsActive = true,
            TileType = 21,
            FrameX = 0,
            FrameY = 0,
            WallType = 1
        };
        tiles[1] = new TileSectionCellData
        {
            IsActive = true,
            TileType = 55,
            FrameX = 0,
            FrameY = 0
        };
        tiles[2] = new TileSectionCellData
        {
            IsActive = true,
            TileType = 378,
            FrameX = 0,
            FrameY = 0
        };

        TileSectionCellData wall = new()
        {
            WallType = 4,
            WallColor = 12,
            InvisibleWall = true
        };
        for (int i = 3; i <= 8; i++)
            tiles[i] = wall;

        tiles[9] = new TileSectionCellData
        {
            IsActive = true,
            TileType = 1,
            FrameX = -1,
            FrameY = -1,
            TileColor = 13,
            Wire = true,
            Wire4 = true,
            Slope = 2
        };
        tiles[10] = new TileSectionCellData
        {
            LiquidAmount = 100,
            LiquidType = TileSectionLiquidType.Lava
        };
        tiles[11] = new TileSectionCellData
        {
            IsActive = true,
            TileType = 1,
            FrameX = -1,
            FrameY = -1,
            LiquidAmount = 200,
            LiquidType = TileSectionLiquidType.Shimmer,
            FullbrightBlock = true,
            FullbrightWall = true
        };
        tiles[12] = new TileSectionCellData
        {
            WallType = 300,
            WallColor = 9,
            InvisibleWall = true
        };
        tiles[13] = new TileSectionCellData
        {
            IsActive = true,
            TileType = 2,
            FrameX = -1,
            FrameY = -1,
            HalfBrick = true,
            Actuator = true,
            InActive = true,
            Wire2 = true,
            Wire3 = true
        };
        tiles[14] = new TileSectionCellData
        {
            IsActive = true,
            TileType = 380,
            FrameX = 36,
            FrameY = 18
        };

        TileSectionCellData platforms = new()
        {
            IsActive = true,
            TileType = 357,
            FrameX = -1,
            FrameY = -1
        };
        for (int i = 15; i <= 29; i++)
            tiles[i] = platforms;

        return new TileSendSection
        {
            StartX = 400,
            StartY = 500,
            Width = 6,
            Height = 5,
            Tiles = tiles,
            Chests =
            [
                new TileSectionChestData
                {
                    ChestId = 40,
                    TileX = 400,
                    TileY = 500,
                    Name = "Ores"
                }
            ],
            Signs =
            [
                new TileSectionSignData
                {
                    SignId = 41,
                    TileX = 401,
                    TileY = 500,
                    Text = "Welcome"
                }
            ],
            TileEntities =
            [
                new TileSectionTileEntityEntry
                {
                    EntityId = 31,
                    Data = new TrainingDummyTileEntitySectionData
                    {
                        TileX = 402,
                        TileY = 500,
                        NpcIndex = 77
                    }
                }
            ]
        };
    }
}
