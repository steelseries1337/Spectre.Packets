<p align="center">
  <img src="assets/banner.png" alt="Spectre.Packets" width="830">
</p>

<p align="center">
  Typed packets for the Terraria 1.4.5 and 1.4.6 network protocol, in C# for .NET 10.
</p>

Spectre.Packets turns Terraria's network messages into C# classes and back. Use it to write a proxy, a server, a bot or a traffic inspector without parsing bytes by hand. It has no dependencies and does not need the game's assemblies.

All messages of the game are covered, ids 1 to 165, and so are the net modules (chat, liquids, pylons, journey powers and others). The [packet reference](docs/packets.md) says what is in each of them, who sends it and what the other side does with it.

## Installation

Clone the repository next to your project and reference it:

```shell
git clone https://github.com/steelseries1337/Spectre.Packets.git
dotnet add reference ../Spectre.Packets/Spectre.Packets.csproj
```

Building it also produces a NuGet package in the output folder. You need the .NET 10 SDK.

## Usage

### Write and read a packet

```csharp
using Spectre.Packets;
using Spectre.Packets.Connection;

byte[] frame = PacketRegistry.Write(new ConnectRequest
{
    Version = ProtocolVersions.V146VersionString, // "Terraria329"
});
// 0F 00 01 0B 54 65 72 72 61 72 69 61 33 32 39

var hello = (ConnectRequest)PacketRegistry.ParseStrict(frame[2], frame.AsSpan(RawPacket.HeaderSize));
Console.WriteLine(hello.Version);
```

A frame is a little-endian `ushort` length that counts itself, one byte of packet id, then the payload.

`ParseStrict` throws when bytes are left over, so a wrong layout shows up at once. For data you do not trust use `TryRead`: it returns false when a payload does not parse.

### Read from a connection

```csharp
using System.Net.Sockets;
using Spectre.Packets;
using Spectre.Packets.Connection;

using var client = new TcpClient();
await client.ConnectAsync("127.0.0.1", 7777);
using var packets = new PacketStream(client.GetStream());

await packets.WriteAsync(new ConnectRequest { Version = ProtocolVersions.V146VersionString });

while (await packets.ReadAsync() is { } raw)
{
    using (raw)
    {
        Console.WriteLine($"{(PacketTypes)raw.Id}: {raw.PayloadLength} bytes");

        if (raw.Parse() is Disconnect)
            break;
    }
}
```

Dispose each `RawPacket` when you are done with it: that returns its buffer to the pool.

### Forward without parsing

```csharp
using Spectre.Packets;

static async Task PumpAsync(Stream source, Stream target, CancellationToken ct)
{
    using var packets = new PacketStream(source);
    while (await packets.ForwardNextAsync(target, ct)) { }
}
```

### Add a packet of your own

```csharp
using Spectre.Packets;

PacketRegistry.Initialize(typeof(ServerLoad).Assembly);

[Packet(200, PacketDirection.ServerToClient)]
public sealed class ServerLoad : PacketBase
{
    public override byte Id => 200;

    public float Load { get; set; }

    public override void Serialize(ref PacketWriter writer) => writer.WriteSingle(Load);

    public override void Deserialize(ref PacketReader reader) => Load = reader.ReadSingle();
}
```

The game ignores ids it does not know, so both sides need the packet.

## Protocol versions

| Terraria | Protocol | Constant |
| --- | --- | --- |
| 1.4.5.0 | 315 | `ProtocolVersions.V1450` |
| 1.4.5.6 | 319 | `ProtocolVersions.V1456` |
| 1.4.5.7 | 325 | `ProtocolVersions.V1457` |
| 1.4.5.8 | 326 | `ProtocolVersions.V1458` |
| 1.4.6 to 1.4.6.2 | 329 | `ProtocolVersions.V146` (default) |

`ProtocolVersions.Current` is 329. When you build these packets yourself, set the fields that select the layout:

- `WorldInfo.Protocol`, for clients of 325 and older
- `EmoteBubble.Protocol`, for clients of 326 and older
- `PlayerAnimation.ItemAnimationMax`, required by 329

[What changed between the versions](docs/protocol-changes.md) is listed packet by packet.

## Writing a server

The library also defines two packets of its own, ids 67 and 250, for talking to a proxy. A server that accepts clients directly should leave them out at startup, before it starts listening:

```csharp
using Spectre.Packets;

PacketRegistry.InitializeFiltered(PacketRegistry.ExcludeProxyPackets, typeof(IPacket).Assembly);
```

## Tests

```shell
dotnet test tests/Spectre.Packets.Tests
```

## License

[MIT](LICENSE)
