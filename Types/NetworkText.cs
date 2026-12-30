using System.Buffers;
using System.Text;
using Spectre.Packets.Internal;

namespace Spectre.Packets.Types;

/// <summary>Text the client renders itself: a literal, a format string or a localization key with substitutions.</summary>
public sealed class NetworkText
{
    private enum Mode : byte
    {
        Literal,
        Formattable,
        LocalizationKey
    }

    // Substitutions nest, and a hostile packet could nest them deep enough to overflow the stack.
    private const int MaxSubstitutionDepth = 8;

    // Shared by a text and all the texts nested in it: "{0}{0}{0}" multiplies at every level,
    // so a frame of 64 KB could otherwise ask for gigabytes.
    private const int MaxRenderedLength = 64 * 1024;

    public static readonly NetworkText Empty = FromLiteral(string.Empty);

    private readonly Mode _mode;
    private readonly string _text;
    private readonly NetworkText[] _substitutions;

    private NetworkText(Mode mode, string? text, NetworkText[] substitutions)
    {
        _mode = mode;
        _text = text ?? string.Empty;
        _substitutions = substitutions;
    }

    /// <summary>The raw text or key. Use <see cref="ToString"/> for the text with its substitutions filled in.</summary>
    public string Text => _text;

    public byte WireMode => (byte)_mode;

    public IReadOnlyList<NetworkText> Substitutions => _substitutions;

    public static NetworkText FromLiteral(string text)
        => new(Mode.Literal, text, []);

    public static NetworkText FromFormattable(string text, params object[] substitutions)
        => new(Mode.Formattable, text, ToNetworkTexts(substitutions));

    public static NetworkText FromKey(string key, params object[] substitutions)
        => new(Mode.LocalizationKey, key, ToNetworkTexts(substitutions));

    public void Serialize(BinaryWriter writer) => BinaryInterop.Write(writer, Serialize);

    public void Serialize(ref PacketWriter writer)
    {
        writer.WriteByte((byte)_mode);
        writer.WriteString(_text);

        if (_mode == Mode.Literal)
            return;

        writer.WriteByte((byte)_substitutions.Length);
        foreach (NetworkText substitution in _substitutions)
            substitution.Serialize(ref writer);
    }

    public static NetworkText Deserialize(BinaryReader reader) => BinaryInterop.Read(reader, Deserialize);

    public static NetworkText Deserialize(ref PacketReader reader) => Deserialize(ref reader, depth: 0);

    public static NetworkText DeserializeLiteral(BinaryReader reader) => BinaryInterop.Read(reader, DeserializeLiteral);

    /// <summary>Reads a text and drops it unless it is a literal, the way the game reads text a client sent.</summary>
    public static NetworkText DeserializeLiteral(ref PacketReader reader)
    {
        NetworkText text = Deserialize(ref reader);
        return text._mode == Mode.Literal ? text : Empty;
    }

    /// <summary>
    /// The library has no language files: a localization key is shown as it is, followed by its substitutions.
    /// A format that is broken or gets too long comes out empty, and so does every format after it.
    /// </summary>
    public override string ToString()
    {
        int remaining = MaxRenderedLength;
        return Render(ref remaining);
    }

    private string Render(ref int remaining)
    {
        if (_mode is not (Mode.Formattable or Mode.LocalizationKey))
            return _text;

        // Each one once, however often the format repeats it.
        var substitutions = new object[_substitutions.Length];
        for (int i = 0; i < substitutions.Length; i++)
            substitutions[i] = _substitutions[i].Render(ref remaining);

        if (_mode == Mode.Formattable)
            return Format(_text, substitutions, ref remaining);

        return substitutions.Length > 0 ? $"{_text} [{string.Join(", ", substitutions)}]" : _text;
    }

    private static string Format(string format, object[] arguments, ref int remaining)
    {
        if (remaining == 0)
            return string.Empty;

        char[] buffer = ArrayPool<char>.Shared.Rent(remaining);
        try
        {
            if (buffer.AsSpan(0, remaining).TryWrite(null, CompositeFormat.Parse(format), out int length, arguments))
            {
                remaining -= length;
                return new string(buffer, 0, length);
            }
        }
        catch (FormatException)
        {
        }
        finally
        {
            ArrayPool<char>.Shared.Return(buffer);
        }

        // One frame has room for thousands of formats that fail slowly, so nothing is formatted after the first.
        remaining = 0;
        return string.Empty;
    }

    private static NetworkText Deserialize(ref PacketReader reader, int depth)
    {
        Mode mode = (Mode)reader.ReadByte();
        string text = reader.ReadString();
        if (mode == Mode.Literal)
            return FromLiteral(text);

        if (depth >= MaxSubstitutionDepth)
            throw new InvalidDataException("NetworkText substitution nesting is too deep.");

        var substitutions = new NetworkText[reader.ReadByte()];
        for (int i = 0; i < substitutions.Length; i++)
            substitutions[i] = Deserialize(ref reader, depth + 1);

        return new NetworkText(mode, text, substitutions);
    }

    private static NetworkText[] ToNetworkTexts(object[]? substitutions)
    {
        if (substitutions is null)
            return [];

        var result = new NetworkText[substitutions.Length];
        for (int i = 0; i < result.Length; i++)
        {
            result[i] = substitutions[i] switch
            {
                NetworkText text => text,
                { } value => FromLiteral(value.ToString() ?? string.Empty),
                null => Empty
            };
        }

        return result;
    }
}
