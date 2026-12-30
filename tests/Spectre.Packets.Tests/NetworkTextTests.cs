using System.Buffers;
using Spectre.Packets.Types;
using Xunit;

namespace Spectre.Packets.Tests;

public sealed class NetworkTextTests
{
    [Fact]
    public void ToString_FillsInTheSubstitutions()
    {
        Assert.Equal("plain {0}", NetworkText.FromLiteral("plain {0}").ToString());
        Assert.Equal("3 of 5", NetworkText.FromFormattable("{0} of {1}", 3, NetworkText.FromLiteral("5")).ToString());
        Assert.Equal("Key.Name", NetworkText.FromKey("Key.Name").ToString());
        Assert.Equal("Key.Name [a, b]", NetworkText.FromKey("Key.Name", "a", "b").ToString());
    }

    [Fact]
    public void ToString_WithABrokenFormat_LeavesTheTextAlone()
    {
        NetworkText text = NetworkText.FromFormattable("{1} is missing", "only one");
        byte[] before = Write(text);

        Assert.Equal(string.Empty, text.ToString());
        Assert.Equal("{1} is missing", text.Text);
        Assert.Equal(before, Write(text));
    }

    [Fact]
    public void ToString_KeepsEscapedBracesAndWidths()
        => Assert.Equal("Steve {joined} |  42|", NetworkText.FromFormattable("{0} {{joined}} |{1,4}|", "Steve", 42).ToString());

    [Fact]
    public void ToString_RepeatsOnEveryLevel_AreCutOff()
    {
        // 276 bytes on the wire, 35 million characters when rendered.
        string repeats = string.Concat(Enumerable.Repeat("{0}", 12));
        NetworkText text = NetworkText.FromFormattable(repeats, "x");
        for (int i = 0; i < 6; i++)
            text = NetworkText.FromFormattable(repeats, text);

        Assert.Equal(string.Empty, text.ToString());
    }

    [Theory]
    [InlineData("{")]
    [InlineData("{0,999999}")]
    public void ToString_AfterAFormatThatFailed_FormatsNothing(string failing)
    {
        NetworkText fine = NetworkText.FromFormattable("{0}", "a");

        NetworkText text = NetworkText.FromKey("Key.Name", fine, NetworkText.FromFormattable(failing, "b"), fine, "c");

        Assert.Equal("Key.Name [a, , , c]", text.ToString());
    }

    [Fact]
    public void DeserializeLiteral_DropsAnythingElse()
    {
        Assert.Equal("hi", ReadLiteral(NetworkText.FromLiteral("hi")).Text);
        Assert.Equal(string.Empty, ReadLiteral(NetworkText.FromKey("Key.Name", "a")).Text);
    }

    [Fact]
    public void Deserialize_RefusesEndlessNesting()
    {
        NetworkText text = NetworkText.FromLiteral("core");
        for (int i = 0; i < 20; i++)
            text = NetworkText.FromFormattable("{0}", text);

        byte[] bytes = Write(text);

        Assert.Throws<InvalidDataException>(() =>
        {
            var reader = new PacketReader(bytes);
            NetworkText.Deserialize(ref reader);
        });
    }

    private static NetworkText ReadLiteral(NetworkText text)
    {
        var reader = new PacketReader(Write(text));
        NetworkText literal = NetworkText.DeserializeLiteral(ref reader);
        reader.EnsureFullyConsumed();
        return literal;
    }

    private static byte[] Write(NetworkText text)
    {
        var buffer = new ArrayBufferWriter<byte>();
        var writer = new PacketWriter(buffer);
        text.Serialize(ref writer);
        return buffer.WrittenSpan.ToArray();
    }
}
