using Godot;
using System;

public partial class BlackMarketStock : Control
{
    [Export] private PlayerDataRes playerData;
    [Export] private BallDisplay ballDisplay;
    [Export] private BlackMarketMoneyControler moneyController;


    private void _on_button_pressed()
    {
        CloseMarket();
    }

    private void _on_black_market_button_pressed()
    {
        ShowMarket();
    }

    public void CloseMarket()
    {
        Visible = false;
    }

    public void ShowMarket()
    {
        Visible = true;
        ballDisplay.InitiDisplay();
        moneyController.UpdateText();
    }
}
