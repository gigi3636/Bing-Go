using Godot;
using System;
using System.Threading.Tasks;

public partial class BlackMarket : Control
{
    [Export] private MarketInventory inventoryRef;
    [Export] private CardInteraction cardInteraction;
    [Export] private RunBallInventoryRes runBallInventory;

    [Export] private RankingCheck rankingCheckRef;
    [Export] private PauseScreen pauseScreen;

    public override void _Ready()
    {
        rankingCheckRef.OnRoundSurvived += ShowMarket;
        cardInteraction.CardChosen += OnCardChosen;

        ShowMarket();
    }

    public override void _ExitTree()
    {
        base._ExitTree();
        rankingCheckRef.OnRoundSurvived -= ShowMarket;
        cardInteraction.CardChosen -= OnCardChosen;
    }


    public void ShowMarket()
    {
        pauseScreen.PauseGame();
        var offers = inventoryRef.InitMarket(3);
        cardInteraction.InitiCards(offers);
        Visible = true;
    }

    private void OnCardChosen(int cardIndex)
    {
        pauseScreen.RestarGame();

        if (cardIndex < 0 || cardIndex >= inventoryRef.currentOffers.Count)
            return;

        var chosen = inventoryRef.currentOffers[cardIndex];
        
        // Le premier argument demande les numero des balles ajouter , prend des numero random dans le ball registery qui sont en basi ball

        runBallInventory.AssignSpecialBalls(chosen.pBallQuantity,chosen.pBallRes.ballEffect, chosen.pBallRes.texture, chosen.pBallRes.ballName);
    }

    public void CloseMarket()
    {
        Visible = false;
    }


}
