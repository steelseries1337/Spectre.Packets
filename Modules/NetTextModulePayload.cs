using Spectre.Packets.Types;

namespace Spectre.Packets.Modules;

/// <summary>A chat message: command and text from a client, author, text and color from the server.</summary>
public sealed class NetTextModulePayload : NetModulePayloadBase
{
    private string _clientCommandId = "Say";
    private string _clientText = string.Empty;
    private byte _serverAuthorId = byte.MaxValue;
    private NetworkText _serverText = NetworkText.Empty;
    private Color3 _serverColor;

    public override ushort ModuleId => (ushort)NetModuleIds.Text;

    /// <summary>Which of the two layouts is written. Setting a property of one side selects it.</summary>
    public NetTextModuleMessageKind Kind { get; private set; } = NetTextModuleMessageKind.ServerChatMessage;

    /// <summary>The chat command, "Say" for plain chat.</summary>
    public string ClientCommandId
    {
        get => _clientCommandId;
        set
        {
            Kind = NetTextModuleMessageKind.ClientChatMessage;
            _clientCommandId = string.IsNullOrWhiteSpace(value) ? "Say" : value;
        }
    }

    public string ClientText
    {
        get => _clientText;
        set
        {
            Kind = NetTextModuleMessageKind.ClientChatMessage;
            _clientText = value ?? string.Empty;
        }
    }

    /// <summary>Player slot of the speaker, 255 for the server.</summary>
    public byte ServerAuthorId
    {
        get => _serverAuthorId;
        set
        {
            Kind = NetTextModuleMessageKind.ServerChatMessage;
            _serverAuthorId = value;
        }
    }

    public NetworkText ServerText
    {
        get => _serverText;
        set => SetServerText(value);
    }

    public Color3 ServerColor
    {
        get => _serverColor;
        set
        {
            Kind = NetTextModuleMessageKind.ServerChatMessage;
            _serverColor = value;
        }
    }

    /// <summary>Same as <see cref="ServerAuthorId"/>.</summary>
    public byte AuthorId
    {
        get => ServerAuthorId;
        set => ServerAuthorId = value;
    }

    /// <summary>0 literal, 1 format string, 2 localization key.</summary>
    public byte NetworkTextMode
    {
        get => _serverText.WireMode;
        set
        {
            Kind = NetTextModuleMessageKind.ServerChatMessage;
            _serverText = CreateNetworkText(value, _serverText.Text, _serverText.Substitutions);
        }
    }

    public string Text
    {
        get => Kind == NetTextModuleMessageKind.ClientChatMessage ? _clientText : _serverText.Text;
        set
        {
            if (Kind == NetTextModuleMessageKind.ClientChatMessage)
            {
                _clientText = value ?? string.Empty;
                return;
            }

            _serverText = CreateNetworkText(
                _serverText.WireMode,
                value ?? string.Empty,
                _serverText.Substitutions);
        }
    }

    public Color3 Color
    {
        get => ServerColor;
        set => ServerColor = value;
    }

    public override void Serialize(ref PacketWriter writer)
    {
        if (Kind == NetTextModuleMessageKind.ClientChatMessage)
        {
            writer.WriteString(_clientCommandId);
            writer.WriteString(_clientText);
            return;
        }

        writer.WriteByte(_serverAuthorId);
        _serverText.Serialize(ref writer);
        _serverColor.Write(ref writer);
    }

    public override void Deserialize(ref PacketReader reader)
    {
        if (TryDeserializeClient(ref reader))
            return;

        Kind = NetTextModuleMessageKind.ServerChatMessage;
        _serverAuthorId = reader.ReadByte();
        _serverText = NetworkText.Deserialize(ref reader);
        _serverColor = Color3.Read(ref reader);
    }

    public override string ToString()
        => Kind == NetTextModuleMessageKind.ClientChatMessage
            ? $"NetText(Client Command=\"{_clientCommandId}\", Text=\"{_clientText}\")"
            : $"NetText(Server Author={_serverAuthorId}, Mode={_serverText.WireMode}, Text=\"{_serverText}\")";

    public static NetTextModulePayload CreateClientMessage(string text, string commandId = "Say")
    {
        return new NetTextModulePayload
        {
            Kind = NetTextModuleMessageKind.ClientChatMessage,
            _clientCommandId = string.IsNullOrWhiteSpace(commandId) ? "Say" : commandId,
            _clientText = text ?? string.Empty
        };
    }

    public static NetTextModulePayload CreateServerMessage(
        NetworkText text,
        Color3 color,
        byte authorId = byte.MaxValue)
    {
        NetTextModulePayload payload = new()
        {
            Kind = NetTextModuleMessageKind.ServerChatMessage,
            _serverAuthorId = authorId,
            _serverColor = color
        };
        payload.SetServerText(text);
        return payload;
    }

    public static NetTextModulePayload CreateServerMessage(
        string text,
        Color3 color,
        byte authorId = byte.MaxValue)
        => CreateServerMessage(NetworkText.FromLiteral(text), color, authorId);

    // Nothing marks the layout. Two strings that use up the payload are taken for a client's message.
    private bool TryDeserializeClient(ref PacketReader reader)
    {
        PacketReader attempt = reader;
        if (!attempt.TryReadString(out string commandId) || string.IsNullOrWhiteSpace(commandId) ||
            !attempt.TryReadString(out string text) || !attempt.End)
        {
            return false;
        }

        Kind = NetTextModuleMessageKind.ClientChatMessage;
        _clientCommandId = commandId;
        _clientText = text;
        reader = attempt;
        return true;
    }

    private void SetServerText(NetworkText? value)
    {
        Kind = NetTextModuleMessageKind.ServerChatMessage;
        _serverText = value ?? NetworkText.Empty;
    }

    /// <summary>For setting mode or text on its own. A literal drops the substitutions.</summary>
    private static NetworkText CreateNetworkText(
        byte mode,
        string text,
        IReadOnlyList<NetworkText> substitutions)
    {
        object[] args = [.. substitutions];
        return mode switch
        {
            1 => NetworkText.FromFormattable(text, args),
            2 => NetworkText.FromKey(text, args),
            _ => NetworkText.FromLiteral(text)
        };
    }
}
