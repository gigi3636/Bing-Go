using Godot;
using System;

public partial class PlayerDataRes : Resource
{
    [Export] public int leaderboardSeed = 0;
    [Export] public double leaderboardStartUnix = 200;

    private const int STARTIN_BINGO_BALLS_AMOUNT = 100;
    private const int START_MONEY_AMOUNT = 300000000;

    public readonly int[] BINGO_BALLS_INCREASE_AMOUNTS =
    {
        5 , 5, 10, 10 , 10, 10,10,15,15
    };

    private readonly int[] BINGO_BALLS_PRICES =
    {
        1, 2, 5, 10, 30, 100, 300, 1000, 3000, 10000
    };

    public int bingoBallsIncreaseIndex { get; private set; } = 0;
    private int bingoBallsPriceIndex = 0;

    public PlayerDataSave playerDataSave { get; private set; }
    public int playerCurrentMoney { get; private set; }
    public int playerTotalMoney { get; private set; }

    public int bingoBallsCurrentPrice = 1;

    private int currentBingoBallsAmount;
    public int CurrentBingoBallsAmount => currentBingoBallsAmount;

    public event Action ActualiseMoney;

    public void SetData(PlayerDataSave pPlayerData)
    {
        playerDataSave = pPlayerData;
    }

    public void DiscountMoney(int pPmount)
    {
        playerCurrentMoney -= pPmount;
        ActualiseMoney?.Invoke();
    }

    public void AddMoney(int pPmount)
    {
        playerCurrentMoney += pPmount;
        playerTotalMoney += pPmount;
        ActualiseMoney?.Invoke();
    }

    public void AddBalls()
    {
        GD.Print("add " +BINGO_BALLS_INCREASE_AMOUNTS[bingoBallsIncreaseIndex]);
        currentBingoBallsAmount += BINGO_BALLS_INCREASE_AMOUNTS[bingoBallsIncreaseIndex];

        if (bingoBallsIncreaseIndex < BINGO_BALLS_INCREASE_AMOUNTS.Length - 1)
        {
            bingoBallsIncreaseIndex++;
        }
    }

    public void IncreaseBallsPrice()
    {
        bingoBallsPriceIndex++;

        if (bingoBallsPriceIndex < BINGO_BALLS_PRICES.Length)
        {
            bingoBallsCurrentPrice = BINGO_BALLS_PRICES[bingoBallsPriceIndex];
        }
        else
        {
            bingoBallsCurrentPrice *= 4;
        }
    }

    public void BuyBall()
    {
        DiscountMoney(bingoBallsCurrentPrice);
    }

    public void StartNewRun()
    {
        playerCurrentMoney = START_MONEY_AMOUNT;
        playerTotalMoney = 0;
        leaderboardSeed = 0;
        leaderboardStartUnix = 0;
        currentBingoBallsAmount = STARTIN_BINGO_BALLS_AMOUNT;

        bingoBallsIncreaseIndex = 0;
        bingoBallsPriceIndex = 0;
        bingoBallsCurrentPrice = BINGO_BALLS_PRICES[0];
        ActualiseMoney?.Invoke();
    }
}