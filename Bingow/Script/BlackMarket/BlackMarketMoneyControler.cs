using Godot;
using System;

public partial class BlackMarketMoneyControler : Node
{
	[Export] private Label moneyCount;
    [Export] private PlayerDataRes playerData;
    [Export] private SaveEvent saveEvent;



    public bool TryUpgrade(BallRes pBallRes)
    {
        if (playerData.playerDataSave.credits >= pBallRes.upgradesPrice[pBallRes.ballLevel])
        {
            playerData.playerDataSave.credits -= pBallRes.upgradesPrice[pBallRes.ballLevel];
            playerData.playerDataSave.ballInventory[pBallRes.ballName].ballLevel++;
            pBallRes.SetLevel(playerData.playerDataSave.ballInventory[pBallRes.ballName].ballLevel);
            saveEvent.EmitSave();
            UpdateText();
            AudioManager.Instance.PlaySfx("CashRegister");
            return true;
        }
        else
        {
            AudioManager.Instance.PlaySfx("Error");

            return false;
        }


    }

	public void UpdateText()
	{
        moneyCount.Text = playerData.playerDataSave.credits.ToString();

    }
}
