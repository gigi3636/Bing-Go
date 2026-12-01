using Godot;
using System;

public partial class TicketSpotUpgrades : IUpgradeGroup
{
    public UpgradeableStat autoStamperUpgrade { get; private set; } = new UpgradeableStat("Auto clicker", new int[] { 40,140,500,1800,6500,25000 });
    public UpgradeableStat autoFillerUpgrade { get; private set; } = new UpgradeableStat("Auto filler", new int[] { 90,300,1100,4000,15000,55000 });
    public UpgradeableStat autoBingoUpgrade { get; private set; } = new UpgradeableStat("Auto bingo", new int[] { 75,250,900,3200,12000 });
    public UpgradeableStat sizeUpgrade { get; private set; } = new UpgradeableStat("Size level", new int[] { 100,450,1800,7000,25000,95000,350000 });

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