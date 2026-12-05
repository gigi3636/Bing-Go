using Godot;
using System;

public partial class TicketSpotUpgrades : IUpgradeGroup
{
    public UpgradeableStat autoStamperUpgrade { get; private set; } = new UpgradeableStat("Auto clicker", new int[] { 80, 480, 1700, 6000, 22000, 80000 });
    public UpgradeableStat autoFillerUpgrade { get; private set; } = new UpgradeableStat("Auto filler", new int[] { 175, 700, 2500, 8500, 32000, 115000 });
    public UpgradeableStat autoBingoUpgrade { get; private set; } = new UpgradeableStat("Auto bingo", new int[] { 110, 550, 2000, 7000, 26000, 95000 });
    public UpgradeableStat sizeUpgrade { get; private set; } = new UpgradeableStat("Size level", new int[] { 120, 500, 2000, 8000, 30000, 110000, 400000 });

    public UpgradeableStat[] AllUpgrades => new UpgradeableStat[]
    {
        autoStamperUpgrade,
        autoFillerUpgrade,
        autoBingoUpgrade,
        sizeUpgrade
    };

    public UpgradeableStat GetStat(TicketSpotUpgradeButton.ShopUpgrades pUpgradeType) => pUpgradeType switch
    {
        TicketSpotUpgradeButton.ShopUpgrades.AutoClicker => autoStamperUpgrade,
        TicketSpotUpgradeButton.ShopUpgrades.AutoFiller => autoFillerUpgrade,
        TicketSpotUpgradeButton.ShopUpgrades.AutoBingo => autoBingoUpgrade,
        TicketSpotUpgradeButton.ShopUpgrades.SizeUpgrade => sizeUpgrade,
        _ => null
    };
}