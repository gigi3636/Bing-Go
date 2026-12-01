using Godot;
using System;

public partial class PlayerDataRes : Resource
{
    [Export] public int leaderboardSeed = 0;
    [Export] public double leaderboardStartUnix = 0;

    private const int STARTIN_BINGO_BALLS_AMOUNT = 10;
    private const int BINGO_BALLS_INCREASE_AMOUNT = 10;

    private readonly int[] BINGO_BALLS_PRICES =
    {
        1, 2, 5, 15, 45, 150, 500, 1800, 6500, 25000
    };

    private int bingoBallsPriceIndex = 0;

    public PlayerDataSave playerDataSave { get; private set; }
    public int playerCurrentMoney { get; private set; }

    private int startMoneyAmount = 100;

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
        ActualiseMoney?.Invoke();
    }

    public void AddBalls()
    {
        currentBingoBallsAmount += BINGO_BALLS_INCREASE_AMOUNT;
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

    public void BuyTick()
    {

    }

    public void StartNewRun()
    {
        playerCurrentMoney = startMoneyAmount;
        currentBingoBallsAmount = STARTIN_BINGO_BALLS_AMOUNT;

        bingoBallsPriceIndex = 0;
        bingoBallsCurrentPrice = BINGO_BALLS_PRICES[0];
        ActualiseMoney?.Invoke();
    }
}