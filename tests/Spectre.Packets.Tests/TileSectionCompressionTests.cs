using Spectre.Packets.Connection;
using Xunit;

namespace Spectre.Packets.Tests;

public sealed class TileSectionCompressionTests
{
    [Fact]
    public void Inflate_GivesBackWhatWasDeflated()
    {
        byte[] section = Wire.Frame(1, 20_000);

        using InflatedSection inflated = TileSectionCompression.Inflate(TileSectionCompression.Deflate(section));
        using BinaryReader reader = inflated.OpenReader();

        Assert.Equal(section, inflated.Span.ToArray());
        Assert.Equal(section, reader.ReadBytes(section.Length + 1));
    }

    [Fact]
    public void Inflate_SectionAboveTheLimit_Throws()
    {
        byte[] section = TileSectionCompression.Deflate(new byte[1000]);

        TileSectionCompression.Inflate(section, maxBytes: 1000).Dispose();
        Assert.Throws<InvalidDataException>(() => TileSectionCompression.Inflate(section, maxBytes: 999).Dispose());
    }

    [Fact]
    public void ReadingThePacket_SectionAboveTheLimit_Throws()
    {
        byte[] section = TileSectionCompression.Deflate(new byte[TileSectionCompression.MaxInflatedBytes + 1]);

        Assert.Throws<InvalidDataException>(() => Wire.Read<TileSendSection>(section));
    }

    [Fact]
    public void Inflate_BrokenPayload_Throws()
        => Assert.Throws<InvalidDataException>(() => TileSectionCompression.Inflate([0xFF, 0xFF, 0xFF]).Dispose());

    [Theory]
    [InlineData(0, 150)]
    [InlineData(200, -1)]
    [InlineData(6000, 6000)]
    public void CountTiles_ImpossibleSize_Throws(short width, short height)
        => Assert.Throws<InvalidDataException>(() => TileSectionCompression.CountTiles(width, height));
}
