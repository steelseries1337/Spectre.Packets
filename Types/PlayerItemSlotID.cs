namespace Spectre.Packets.Types;

/// <summary>The first slot of each part of a player's items, as one numbering.</summary>
public static class PlayerItemSlotID
{
    public const int Inventory0 = 0;
    public const int InventoryMouseItem = 58;
    public const int Armor0 = 59;
    public const int Dye0 = 79;
    public const int Misc0 = 89;
    public const int MiscDye0 = 94;
    public const int Bank1_0 = 99;
    public const int Bank2_0 = 299;
    public const int TrashItem = 499;
    public const int Bank3_0 = 500;
    public const int Bank4_0 = 700;
    public const int Loadout1_Armor_0 = 900;
    public const int Loadout1_Dye_0 = 920;
    public const int Loadout2_Armor_0 = 930;
    public const int Loadout2_Dye_0 = 950;
    public const int Loadout3_Armor_0 = 960;
    public const int Loadout3_Dye_0 = 980;
    public const int Count = 990;

    private static readonly SlotRange[] SentOnJoin =
    [
        new(Inventory0, 59),
        new(Armor0, 20),
        new(Dye0, 10),
        new(Misc0, 5),
        new(MiscDye0, 5),
        new(Bank1_0, 40),
        new(Bank2_0, 40),
        new(TrashItem, 1),
        new(Bank3_0, 40),
        new(Bank4_0, 40),
        new(Loadout1_Armor_0, 20),
        new(Loadout1_Dye_0, 10),
        new(Loadout2_Armor_0, 20),
        new(Loadout2_Dye_0, 10),
        new(Loadout3_Armor_0, 20),
        new(Loadout3_Dye_0, 10)
    ];

    /// <summary>The slots a joining client sends, in its order. A bank is numbered for 200 slots but has 40.</summary>
    public static IEnumerable<int> GetHandshakeSlots() => SentOnJoin.SelectMany(range => range.Enumerate());
}
