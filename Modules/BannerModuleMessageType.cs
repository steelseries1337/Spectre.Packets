namespace Spectre.Packets.Modules;

public enum BannerModuleMessageType : byte
{
    FullState = 0,
    KillCountUpdate = 1,
    ClaimCountUpdate = 2,
    ClaimRequest = 3,
    ClaimResponse = 4
}
