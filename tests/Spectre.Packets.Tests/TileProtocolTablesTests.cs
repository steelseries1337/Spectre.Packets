using Spectre.Packets.Types;
using Xunit;

namespace Spectre.Packets.Tests;

public sealed class TileProtocolTablesTests
{
    [Fact]
    public void FrameImportantTiles_AreTheOnesOfTheGame()
    {
        Assert.Equal(412, TileProtocolTables.FrameImportantTileTypes.Count);

        // The game adds these outside of its long list, so they are easy to miss.
        ushort[] addedElsewhere = [435, 436, 437, 438, 439, 647, 648, 649, 650, 651, 652, 693, 694, 706, 753];
        Assert.All(addedElsewhere, tileType => Assert.Contains(tileType, TileProtocolTables.FrameImportantTileTypes));
    }

    [Fact]
    public void NeedsFrameData_AgreesWithTheSet()
    {
        for (int tileType = 0; tileType <= ushort.MaxValue; tileType++)
        {
            Assert.Equal(
                TileProtocolTables.FrameImportantTileTypes.Contains((ushort)tileType),
                TileProtocolTables.NeedsFrameData((ushort)tileType));
        }
    }
}
