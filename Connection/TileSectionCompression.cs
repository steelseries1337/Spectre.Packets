using System.Buffers;
using System.IO.Compression;
using Spectre.Packets.Internal;

namespace Spectre.Packets.Connection;

/// <summary>For code that edits the bytes of packet 10 without parsing them into a <see cref="TileSendSection"/>.</summary>
public static class TileSectionCompression
{
    // A payload is compressed and carries its own dimensions, so both are capped before they are trusted.
    // Real sections stay far below these limits.
    public const int MaxInflatedBytes = 8 * 1024 * 1024;
    public const int MaxTileCount = 1 << 20;

    /// <summary>Throws <see cref="InvalidDataException"/> for dimensions that no section can have.</summary>
    public static int CountTiles(short width, short height)
    {
        if (width <= 0 || height <= 0 || width * height > MaxTileCount)
        {
            throw new InvalidDataException(
                $"Tile section dimensions out of range: {width}x{height} (max {MaxTileCount} tiles).");
        }

        return width * height;
    }

    /// <summary>
    /// Throws <see cref="InvalidDataException"/> for a broken payload
    /// and for one that gets larger than <paramref name="maxBytes"/>.
    /// </summary>
    public static InflatedSection Inflate(ReadOnlySpan<byte> payload, int maxBytes = MaxInflatedBytes)
    {
        byte[] input = ArrayPool<byte>.Shared.Rent(payload.Length);
        var inflated = new PooledByteBufferWriter(4096);
        try
        {
            payload.CopyTo(input);
            using var deflate = new DeflateStream(
                new MemoryStream(input, 0, payload.Length, writable: false),
                CompressionMode.Decompress);

            int read;
            while ((read = deflate.Read(inflated.GetSpan(4096))) > 0)
            {
                inflated.Advance(read);
                if (inflated.WrittenCount > maxBytes)
                    throw new InvalidDataException("Decompressed tile section exceeds the maximum allowed size.");
            }

            return new InflatedSection(inflated);
        }
        catch
        {
            inflated.Dispose();
            throw;
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(input);
        }
    }

    public static byte[] Deflate(ReadOnlySpan<byte> section)
    {
        using var output = new MemoryStream();
        using (var deflate = new DeflateStream(output, CompressionMode.Compress, leaveOpen: true))
            deflate.Write(section);

        return output.ToArray();
    }
}
