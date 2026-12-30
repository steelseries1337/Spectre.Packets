namespace Spectre.Packets.Modules;

/// <summary>Numbered as in protocol 325 and later. Until 324 there was no aquatic walker and no turtle.</summary>
public enum LeashedEntityNetworkType : int
{
    None = 0,
    Kite = 1,
    WalkerCritter = 2,
    AquaticWalkerCritter = 3,
    CrawlerCritter = 4,
    SnailCritter = 5,
    TurtleCritter = 6,
    RunnerCritter = 7,
    FlyerCritter = 8,
    NormalButterflyCritter = 9,
    EmpressButterflyCritter = 10,
    HellButterflyCritter = 11,
    FireflyCritter = 12,
    ShimmerFlyCritter = 13,
    DragonflyCritter = 14,
    CrawlingFlyCritter = 15,
    BirdCritter = 16,
    WaterfowlCritter = 17,
    FishCritter = 18,
    FairyCritter = 19,
    JumperCritter = 20,
    WaterStriderCritter = 21
}
