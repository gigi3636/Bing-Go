using Godot;
using System;

public partial class BingoCageUpgrade : IUpgradeGroup
{
    public UpgradeableStat ballManualCd { get; private set; } = new UpgradeableStat("Manual cooldown", new int[] { 40, 290, 1000, 3200, 10000, 32000, 100000, 320000 });
    public UpgradeableStat cageCapacity { get; private set; } = new UpgradeableStat("Cage capacity", new int[] { 60, 340, 1150, 3800, 12000, 38000, 120000, 380000 });
    public UpgradeableStat ballPerS { get; private set; } = new UpgradeableStat("Auto ball par second", new int[] { 140, 620, 2200, 7500, 24000, 75000, 220000, 650000, 1800000, 5000000 });

    public UpgradeableStat[] AllUpgrades => new UpgradeableStat[]
    {
        ballManualCd,
        cageCapacity,
        ballPerS
    };

    public UpgradeableStat GetStat(TicketSpotUpgradeButton.ShopUpgrades pUpgradeType) => pUpgradeType switch
    {
        TicketSpotUpgradeButton.ShopUpgrades.ManualCd => ballManualCd,
        TicketSpotUpgradeButton.ShopUpgrades.CageCapacity => cageCapacity,
        TicketSpotUpgradeButton.ShopUpgrades.BallPerS => ballPerS,
        _ => null
    };
}