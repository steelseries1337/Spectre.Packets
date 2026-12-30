namespace Spectre.Packets.Proxy;

public enum ProxyControlKind : byte
{
    Event = 0,
    Request = 1,
    Response = 2,
    Error = 3,
    Ack = 4,
}
