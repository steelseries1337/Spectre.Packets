namespace Spectre.Packets.Proxy;

public enum ProxyPlaceholderKind : short
{
    RealClientIp = 0,
    SwitchServer = 1,
    SwitchServerManual = 2
}
