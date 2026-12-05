using Godot;
using System;

public partial class PrinterUpgrade : IUpgradeGroup
{

    public UpgradeableStat unlockPrinter { get; private set; } = new UpgradeableStat("Unlock", new int[] { 5500 });
    public UpgradeableStat printingSpeed { get; private set; } = new UpgradeableStat("Printer speed", new int[] { 11000, 24000, 55000, 130000, 320000, 800000, 2000000 });
    public UpgradeableStat printerSize { get; private set; } = new UpgradeableStat("Printer size", new int[] { 500, 1500, 8000, 25000, 85000, 300000, 1100000 });

    public UpgradeableStat[] AllUpgrades => new UpgradeableStat[]
    {
        printingSpeed
    };


    // return thet stats with the enum type in param
    public UpgradeableStat GetStat(TicketSpotUpgradeButton.ShopUpgrades pUpgradeType) => pUpgradeType switch
    {
        TicketSpotUpgradeButton.ShopUpgrades.UnlockPrinter => unlockPrinter,
        TicketSpotUpgradeButton.ShopUpgrades.PintingSpeed => printingSpeed,
        TicketSpotUpgradeButton.ShopUpgrades.PrinterSize => printerSize,
        _ => null
    };
}
