using Godot;
using System;
using System.Collections.Generic;

public partial class BingoCage : Node
{
    [Export] private BallSpawner ballSpawnerRef;
    [Export] private BallListManager ballListManagerRef;
    [Export] private AutoBall autoBallRef;
    [Export] private BallVisualDisplayer ballVisualDisplayerRef;
    [Export] private PlayerDataRes playerStatusRef;
    [Export] private CrankManager crankManagerRef;

    [Export] private RunBallInventoryRes runBallInventory;

    private RandomNumberGenerator rand = new RandomNumberGenerator();

    public event Action<int> OnNewBall;

    public BingoCageUpgrade bingoCageUpgrade { get; private set; } = new BingoCageUpgrade();

    

    private int lowestBallWeight = 1;
    private int increaseBallWeight = 4;

    #region ready
    public override void _Ready()
    {
        autoBallRef.OnBallSpawnerTimeout += HandleNewBallRequest;
        crankManagerRef.OnCrankActionned += HandleNewBallRequest;
        TicketEventBus.OnUpgradeBought += UpdateUpgradesStatus;
        runBallInventory.InitializeRegistry(playerStatusRef.CurrentBingoBallsAmount);
        //AssignSpecialBalls(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32, 33, 34, 35, 36, 37, 38, 39, 40, 41, 42, 43, 44, 45, 46, 47, 48, 49, 50, 51, 52, 53, 54, 55, 56, 57, 58, 59, 60, 61, 62, 63, 64, 65, 66, 67, 68, 69, 70, 71, 72, 73, 74, 75, 76, 77, 78, 79, 80, 81, 82, 83, 84, 85, 86, 87, 88, 89, 90, 91, 92, 93, 94, 95, 96, 97, 98, 99 }, () => new MultiplierBall(1), ballsTextures[2]);
        //AssignSpecialBalls(new int[] {  1 , 3 , 5 , 10 }, () => new MultiplierBall(1), ballsTextures[2]);
        UpdateUpgradesStatus();
    }



    public override void _ExitTree()
    {
        autoBallRef.OnBallSpawnerTimeout -= HandleNewBallRequest;
        crankManagerRef.OnCrankActionned -= HandleNewBallRequest;

        TicketEventBus.OnUpgradeBought -= UpdateUpgradesStatus;

    }

    private void UpdateUpgradesStatus()
    {
        autoBallRef.UpdateUpgradeStatus(bingoCageUpgrade.ballPerS.level);
        ballListManagerRef.UpdateUpgradeStatus(bingoCageUpgrade.cageCapacity.level);
        crankManagerRef.UpdateUpgradeStatus(bingoCageUpgrade.ballManualCd.level);

        ballVisualDisplayerRef.UpdateTubeSize(ballListManagerRef.ContainerCapacity);
    }
    #endregion

    private void HandleNewBallRequest()
    {
        int lTotalWeight = 0;
        List<int> lAvailableBalls = new List<int>();
        // Get all the numbers alredy present in the screen
        List<int> lBallNumbersUsed = ballListManagerRef.GetBallNumbers();

        // calcul all the weight of the ball in the bingo cage
        for (int i = 0; i <= runBallInventory.ballDataRegistry.Count - 1; i++)
        {
            // dont take the number alredy out of the bingo cage 
            if (!lBallNumbersUsed.Contains(i))
            {
                lTotalWeight += runBallInventory.ballWeights[i];
                lAvailableBalls.Add(i);
            }
        }

        // Take a random number betwen the total weight
        int lRandomValue = rand.RandiRange(1, lTotalWeight);
        int lSelectedBall = lAvailableBalls[0];
        int lCurrentSum = 0;

        // check if the weight picked is in on number weight
        foreach (int lBall in lAvailableBalls)
        {
            lCurrentSum += runBallInventory.ballWeights[lBall];

            // if the number is lower than this its this ball picked
            if (lRandomValue <= lCurrentSum)
            {
                lSelectedBall = lBall;
                break;
            }
        }

        // Total weight adjustement
        foreach (int lBall in lAvailableBalls)
        {
            if (lBall == lSelectedBall)
            {
                //  this ball juste get out , put his weight at lowest
                runBallInventory.ballWeights[lBall] = lowestBallWeight;
            }
            else
            {
                // this ball didnt get out , increase her probability of being picked
                runBallInventory.ballWeights[lBall] += increaseBallWeight;
            }
        }


        // Create new ball and take reference for adding it to the list
        BingoBall newBall = ballSpawnerRef.SpawnBall(lSelectedBall, runBallInventory.ballDataRegistry[lSelectedBall]);

        BingoBall ejectedBall = ballListManagerRef.AddBall(newBall);
        if (ejectedBall != null)
        {
            ballVisualDisplayerRef.EjectBall(ejectedBall);
        }

        ballVisualDisplayerRef.AddAndShiftBalls(newBall, ballListManagerRef.CurrentBingoBalls);

        OnNewBall?.Invoke(lSelectedBall);
    }


    public bool IsNumbersAllowed(int pNumbers)
    {   
        return ballListManagerRef.GetBallNumbers().Contains(pNumbers);
       
    }

    public BallEffectRes GetNumberEffect(int pNumber)
    {
        return runBallInventory.ballDataRegistry[pNumber].ballEffect;
    }

    public List<int> GetCurrentBalls()
    {
        return ballListManagerRef.GetBallNumbers();

    }

}