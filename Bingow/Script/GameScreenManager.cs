using Godot;
using System;
using System.Collections;
using static TicketSpotUpgradeButton;

// This script link the bingo cage with the numbers stamped by the player  , the ticket spot with the money controller

public partial class GameScreenManager : Node
{
    [Export] private BingoCage bingoCageRef;
    [Export] private TicketFullScreen ticketFullScreenRef;
    [Export] private TicketSpot[] ticketSpotArray;
    [Export] private MoneyController moneyControllerRef;
    [Export] private TicketQueu ticketQueuRef;
    [Export] private Shop shopRef;
    [Export] private TicketPrinter ticketPrinterRef;

    [Export] private Texture2D[] shopTextures;

    public override void _Ready()
    {

        ticketFullScreenRef.OnTicketStamped += HandleStampedNumbers;

        shopRef.AddUniqueItem("Bingo cage",
            bingoCageRef.bingoCageUpgrade, shopTextures[2], true,
            ShopUpgrades.ManualCd,
            ShopUpgrades.BallPerS,
            ShopUpgrades.CageCapacity);

        shopRef.AddUniqueItem("Ticket printer",
            ticketPrinterRef.globalUpgrade, shopTextures[1], true,
            ShopUpgrades.UnlockPrinter,
            ShopUpgrades.PintingSpeed,
            ShopUpgrades.PrinterSize);



        foreach (TicketSpot lTicketSpot in ticketSpotArray)
        {
            lTicketSpot.OnPurchaseRequested += moneyControllerRef.TicketSpotPurchase;
            bingoCageRef.OnNewBall += lTicketSpot.AutoStamperRef.VerifyGrid;
            lTicketSpot.AutoStamperRef.Initialize(bingoCageRef.IsNumbersAllowed, bingoCageRef.GetCurrentBalls, bingoCageRef.GetNumberEffect);
            lTicketSpot.AutoFillerRef.Initialize(ticketQueuRef);
            lTicketSpot.AutoBingo.Initialize();
            
            


            shopRef.AddSpotItem(lTicketSpot, shopTextures[0], lTicketSpot.isPrimaryUnlocked,
                ShopUpgrades.AutoClicker,
                ShopUpgrades.AutoBingo,
                ShopUpgrades.AutoFiller,
                ShopUpgrades.SizeUpgrade);

            lTicketSpot.OnUpgradeShopClicked += shopRef.OpenSpecificWindow;


        }
        shopRef.OnAnyItemUpgradeRequested += moneyControllerRef.UpgradeAugment;



    }

    // When a number is stamped by the player
    private void HandleStampedNumbers(int pCellNumbers, Ticket pTicketStamped)
    {
        // Check if this number is currently displayed in the bingoCage
        bool lIsNumbersAllowed = bingoCageRef.IsNumbersAllowed(pCellNumbers);
        BallEffectRes lBallEffect = bingoCageRef.GetNumberEffect(pCellNumbers);

        // Update the ticket information about this stamped number
        pTicketStamped.UpdateStampedNumber(pCellNumbers, lIsNumbersAllowed, lBallEffect, false);


    }

    public override void _ExitTree()
    {
        ticketFullScreenRef.OnTicketStamped -= HandleStampedNumbers;

        foreach (TicketSpot lTicketSpot in ticketSpotArray)
        {
            lTicketSpot.OnPurchaseRequested -= moneyControllerRef.TicketSpotPurchase;
            lTicketSpot.OnUpgradeShopClicked -= shopRef.OpenSpecificWindow;

            bingoCageRef.OnNewBall -= lTicketSpot.AutoStamperRef.VerifyGrid;
        }
        shopRef.OnAnyItemUpgradeRequested -= moneyControllerRef.UpgradeAugment;

    }
}
