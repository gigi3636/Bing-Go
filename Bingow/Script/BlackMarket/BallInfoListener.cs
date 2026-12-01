using Godot;
using System;

public partial class BallInfoListener : Node2D
{
    [Export] private BallInfo ballInfoRef;
    [Export] private BallUpgrader ballUpgraderRef;
    [Export] private BlackMarketMoneyControler blackMarketMoneyControlerRef;

    public BallRes currentBallShowed;

    public override void _Ready()
    {
        ballUpgraderRef.OnUpgradeRequested += () => Upgrade(currentBallShowed);
    }
    public override void _ExitTree()
    {
        ballUpgraderRef.OnUpgradeRequested -= () => Upgrade(currentBallShowed);
    }

    public void OnVisualUpdateRequested(BallRes pBallRes)
    {
        currentBallShowed = pBallRes;
        ballInfoRef.ShowBall(currentBallShowed.texture, currentBallShowed.ballDesc, currentBallShowed.ballName, currentBallShowed.upgradesPrice[currentBallShowed.ballLevel]);
        ballUpgraderRef.UpdateVisuel(pBallRes);
    }

    private void Upgrade(BallRes pBallRes)
    {
        if (blackMarketMoneyControlerRef.TryUpgrade(pBallRes))
        {
            OnVisualUpdateRequested(pBallRes);
        }
    }
}
