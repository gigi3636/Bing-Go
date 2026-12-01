using Godot;
using System;

public partial class PrinterUpgrade : IUpgradeGroup
{

    public UpgradeableStat unlockPrinter { get; private set; } = new UpgradeableStat("Unlock", new int[] { 100});
    public UpgradeableStat printingSpeed { get; private set; } = new UpgradeableStat("Printer speed", new int[] { 90, 300, 1000, 3500, 12000, 42000,150000 });
    public UpgradeableStat printerSize { get; private set; } = new UpgradeableStat("Printer size", new int[] { 200,850,3500,14000,55000,200000,750000  });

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
