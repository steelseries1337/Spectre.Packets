using Spectre.Packets.Modules;
using Spectre.Packets.Types;
using Xunit;

namespace Spectre.Packets.Tests;

public sealed class NetTextModuleTests
{
    [Fact]
    public void ServerMessage_KeepsNestedSubstitutions()
    {
        byte[] payload = Payload(writer =>
        {
            writer.Write((byte)255); // author
            writer.Write((byte)2);   // localization key
            writer.Write("LegacyMultiplayer.19");
            writer.Write((byte)2);
            writer.Write((byte)0);   // literal
            writer.Write("Spectre");
            writer.Write((byte)1);   // format string
            writer.Write("{0} joined");
            writer.Write((byte)1);
            writer.Write((byte)0);
            writer.Write("42");
            writer.Write([255, 240, 20]);
        });

        NetTextModulePayload module = Parse(payload);

        Assert.Equal(NetTextModuleMessageKind.ServerChatMessage, module.Kind);
        Assert.Equal(255, module.ServerAuthorId);
        Assert.Equal(new Color3(255, 240, 20), module.ServerColor);
        Assert.Equal("LegacyMultiplayer.19", module.Text);
        Assert.Equal(2, module.NetworkTextMode);

        IReadOnlyList<NetworkText> substitutions = module.ServerText.Substitutions;
        Assert.Equal(["Spectre", "{0} joined"], substitutions.Select(text => text.Text));
        Assert.Equal("42", Assert.Single(substitutions[1].Substitutions).Text);
    }

    [Fact]
    public void ServerMessage_LiteralHasNoSubstitutionCount()
    {
        byte[] payload = Payload(writer =>
        {
            writer.Write((byte)42);
            writer.Write((byte)0);
            writer.Write("plain text");
            writer.Write([1, 2, 3]);
        });

        NetTextModulePayload module = Parse(payload);

        Assert.Equal(NetTextModuleMessageKind.ServerChatMessage, module.Kind);
        Assert.Equal(42, module.ServerAuthorId);
        Assert.Equal("plain text", module.ServerText.Text);
        Assert.Empty(module.ServerText.Substitutions);
    }

    [Fact]
    public void ClientMessage_IsToldApartFromAServerMessage()
    {
        byte[] payload = Payload(writer =>
        {
            writer.Write("Say");
            writer.Write("hello world");
        });

        NetTextModulePayload module = Parse(payload);

        Assert.Equal(NetTextModuleMessageKind.ClientChatMessage, module.Kind);
        Assert.Equal("Say", module.ClientCommandId);
        Assert.Equal("hello world", module.ClientText);
    }

    // The author is one byte, and so is the length of the command in a client's message.
    [Fact]
    public void ServerMessage_IsRecognisedForEveryAuthor()
    {
        for (int author = 0; author <= byte.MaxValue; author++)
        {
            byte[] payload = Payload(writer =>
            {
                writer.Write((byte)author);
                writer.Write((byte)0);
                writer.Write("привет");
                writer.Write([255, 255, 255]);
            });

            NetTextModulePayload module = Parse(payload);

            Assert.Equal(NetTextModuleMessageKind.ServerChatMessage, module.Kind);
            Assert.Equal(author, module.ServerAuthorId);
        }
    }

    [Fact]
    public void ClientMessage_WithoutACommandIsRejected()
    {
        byte[] payload = Payload(writer =>
        {
            writer.Write("");
            writer.Write("hello");
        });

        Assert.Throws<EndOfStreamException>(() => Parse(payload));
    }

    private static NetTextModulePayload Parse(byte[] payload)
    {
        var packet = Wire.Read<LoadNetModulePacket>(payload);
        Assert.Equal(payload, Wire.Write(packet));
        return Assert.IsType<NetTextModulePayload>(packet.Module);
    }

    private static byte[] Payload(Action<BinaryWriter> write)
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        writer.Write((ushort)NetModuleIds.Text);
        write(writer);
        return stream.ToArray();
    }
}
