using Godot;
using System;

public partial class BingoCageUpgrade : IUpgradeGroup
{
    public UpgradeableStat ballManualCd { get; private set; } = new UpgradeableStat("Manual cooldown", new int[] { 25, 70 , 200 , 600 , 1800 , 5500, 18000 , 60000 });
    public UpgradeableStat cageCapacity { get; private set; } = new UpgradeableStat("Cage capacity", new int[] { 35 , 110 , 350 , 1100, 3500, 11000, 35000, 110000 });
    public UpgradeableStat ballPerS { get; private set; } = new UpgradeableStat("Auto ball par second", new int[] { 60,160,450,1300,3800,11000,32000,95000 });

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