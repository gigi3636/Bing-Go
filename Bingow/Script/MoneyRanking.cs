using Godot;
using System;
using System.Globalization;

public partial class MoneyRanking : Node
{
    [Export] private PlayerDataRes playerStatusRes;
    [Export] private RankingCheck rankingCheck;

    [Export] private Control upperContainer;
    [Export] private Control playerContainer;
    [Export] private Control lowerContainer;

    [Export] private Label nextMoneyLabelRef;
    [Export] private Label lastMoneyLabelRef;
    [Export] private Label playerRankLabel;
    [Export] private Label nexRankLabel;
    [Export] private Label lastRankLabel;

    [ExportGroup("Reglages de simulation des bots")]
    [Export] private double startMoney = 100;
    [Export] private double roundDurationSeconds = 180.0; 
    [Export] private double luckVariance = 0.12;          
    [Export] private double spendMinRatio = 0.20;        
    [Export] private double spendMaxRatio = 0.45;         
    [Export] private float buyIntervalMin = 6.0f;        
    [Export] private float buyIntervalMax = 18.0f;        
    [Export] private float critChance = 0.08f;           

    private const int PLAYER_NUMBER = RankingCheck.PLAYER_START;
    private const int BOT_COUNT = PLAYER_NUMBER - 1;
    private const double SPEND_COMPENSATION = 1.10;       

    private struct BotState
    {
        public double Money;
        public double TargetRate;     
        public double LuckFactor;      
        public double RecoverySpeed;  
        public double GainTimer;      
        public double BuyTimer;       
    }

    private BotState[] bots = new BotState[BOT_COUNT];
    private RandomNumberGenerator simRng = new RandomNumberGenerator();
    private double elapsedSeconds = 0.0;

    public int currentRank { get; private set; } = PLAYER_NUMBER;
    private int displayedRank = PLAYER_NUMBER;
    private double nextMoneyCap = double.NaN;
    private double lastMoneyCap = double.NaN;

    private bool isAnimating = false;
    private int activeBotCount = BOT_COUNT;

    private float upperOriginalY;
    private float playerOriginalY;
    private float lowerOriginalY;

    public override void _Ready()
    {
        rankingCheck.OnRemoveRank += RemovRanks;
        var rand = new RandomNumberGenerator();

        if (playerStatusRes.leaderboardSeed == 0)
        {
            playerStatusRes.leaderboardSeed = (int)(rand.Randi() % int.MaxValue) + 1;
            playerStatusRes.leaderboardStartUnix = Time.GetUnixTimeFromSystem();
        }

        simRng.Seed = (ulong)playerStatusRes.leaderboardSeed;
        elapsedSeconds = Math.Max(0, Time.GetUnixTimeFromSystem() - playerStatusRes.leaderboardStartUnix);

        GenerateBots(playerStatusRes.leaderboardSeed);

        upperOriginalY = upperContainer.Position.Y;
        playerOriginalY = playerContainer.Position.Y;
        lowerOriginalY = lowerContainer.Position.Y;

        ComputeLeaderboard();
        displayedRank = currentRank;
        UpdateUI();
    }

    public override void _ExitTree()
    {
        rankingCheck.OnRemoveRank -= RemovRanks;
    }

    private void GenerateBots(int seed)
    {
        var rng = new RandomNumberGenerator();
        int[] cutoffs = rankingCheck.RoundCutoffs;
        double[] targets = rankingCheck.RoundTargetMoney;
        int rounds = Math.Min(cutoffs.Length, targets.Length);

        int[] gateIdx = new int[rounds];
        double[] gateRate = new double[rounds];

        for (int r = 0; r < rounds; r++)
        {
            gateIdx[r] = Math.Clamp(cutoffs[r] - 1, 0, BOT_COUNT - 1);
            double roundNum = r + 1;
            gateRate[r] = Math.Log(Math.Max(1.01, targets[r] / startMoney)) / roundNum;
        }

        double weakestRate = gateRate[0] * 0.25;
        double initialRounds = elapsedSeconds / roundDurationSeconds;

        for (int i = 0; i < BOT_COUNT; i++)
        {
            rng.Seed = (ulong)seed * 1000UL + (ulong)i;

            double baseRate;
            if (i >= gateIdx[0])
            {
                int span = (BOT_COUNT - 1) - gateIdx[0];
                double t = span > 0 ? (double)(i - gateIdx[0]) / span : 0.0;
                baseRate = gateRate[0] + (weakestRate - gateRate[0]) * t;
            }
            else if (i <= gateIdx[rounds - 1])
            {
                baseRate = gateRate[rounds - 1];
            }
            else
            {
                baseRate = gateRate[0];
                for (int r = 0; r < rounds - 1; r++)
                {
                    if (i <= gateIdx[r] && i >= gateIdx[r + 1])
                    {
                        int span = gateIdx[r] - gateIdx[r + 1];
                        double t = span > 0 ? (double)(gateIdx[r] - i) / span : 0.0;
                        baseRate = gateRate[r] + (gateRate[r + 1] - gateRate[r]) * t;
                        break;
                    }
                }
            }

            double luck = 1.0 + rng.RandfRange((float)-luckVariance, (float)luckVariance);

            double initialMoney = elapsedSeconds <= 0.1
                ? startMoney
                : startMoney * Math.Exp(baseRate * initialRounds) * luck;

            bots[i] = new BotState
            {
                Money = initialMoney,
                TargetRate = baseRate,
                LuckFactor = luck,
                RecoverySpeed = rng.RandfRange(0.18f, 0.35f),
                GainTimer = rng.RandfRange(0.15f, 0.8f),
                BuyTimer = rng.RandfRange(buyIntervalMin * 0.5f, buyIntervalMax)
            };
        }
    }

    private void SimulateBots(double delta)
    {
        elapsedSeconds += delta;
        double roundsElapsed = elapsedSeconds / roundDurationSeconds;

        for (int i = 0; i < activeBotCount; i++)
        {
            ref BotState bot = ref bots[i];

            double expected = startMoney * Math.Exp(bot.TargetRate * roundsElapsed)
                              * bot.LuckFactor * SPEND_COMPENSATION;

            bot.GainTimer -= delta;
            if (bot.GainTimer <= 0.0)
            {
                double tickInterval = simRng.RandfRange(0.2f, 0.85f);
                bot.GainTimer = tickInterval;

                double baseIncome = expected * (bot.TargetRate / roundDurationSeconds) * tickInterval;

                double catchUp = 0.0;
                if (bot.Money < expected)
                {
                    catchUp = (expected - bot.Money) * bot.RecoverySpeed * tickInterval;
                }
                else
                {
                    baseIncome *= 0.55;
                }

                double variance = simRng.RandfRange(0.4f, 1.6f);
                if (simRng.Randf() < critChance)
                {
                    variance *= simRng.RandfRange(2.0f, 3.5f); 
                }

                bot.Money += Math.Max(0.0, (baseIncome + catchUp) * variance);
            }

            bot.BuyTimer -= delta;
            if (bot.BuyTimer <= 0.0)
            {
                bot.BuyTimer = simRng.RandfRange(buyIntervalMin, buyIntervalMax);

                if (bot.Money > startMoney * 1.05 && bot.Money >= expected * 0.80)
                {
                    double spendRatio = simRng.RandfRange((float)spendMinRatio, (float)spendMaxRatio);
                    bot.Money *= (1.0 - spendRatio);
                }
            }
        }
    }

    private void ComputeLeaderboard()
    {
        double money = playerStatusRes.playerCurrentMoney;

        int botsAbove = 0;
        double closestAbove = double.MaxValue;
        double closestBelow = double.MinValue;

        for (int i = 0; i < activeBotCount; i++)
        {
            double v = Math.Round(bots[i].Money);

            if (v >= money)
            {
                botsAbove++;
                if (v < closestAbove) closestAbove = v;
            }
            else if (v > closestBelow)
            {
                closestBelow = v;
            }
        }

        currentRank = botsAbove + 1;
        nextMoneyCap = botsAbove > 0 ? closestAbove : double.NaN;
        lastMoneyCap = botsAbove < activeBotCount ? closestBelow : double.NaN;
    }

    public override void _Process(double delta)
    {
        SimulateBots(delta);

        if (isAnimating) return;

        ComputeLeaderboard();

        if (currentRank < displayedRank)
            RankChangeSequence(true);
        else if (currentRank > displayedRank)
            RankChangeSequence(false);
        else
            UpdateUI();
    }

    private void RankChangeSequence(bool rankUp)
    {
        isAnimating = true;
        displayedRank = currentRank;

        Control moving = rankUp ? upperContainer : lowerContainer;
        Control leaving = rankUp ? lowerContainer : upperContainer;
        float movingOriginalY = rankUp ? upperOriginalY : lowerOriginalY;
        float movingTargetY = rankUp ? lowerOriginalY : upperOriginalY;
        float leavingOriginalY = rankUp ? lowerOriginalY : upperOriginalY;
        float leavingOffset = rankUp ? 60f : -60f;

        playerContainer.SelfModulate = rankUp
            ? nextMoneyLabelRef.LabelSettings.FontColor
            : lastMoneyLabelRef.LabelSettings.FontColor;

        float scaleTarget = rankUp ? 1.2f : 0.9f;

        Tween tween = CreateTween();
        tween.SetParallel(true);

        playerContainer.PivotOffset = playerContainer.Size / 2;
        tween.TweenProperty(playerContainer, "scale", new Vector2(scaleTarget, scaleTarget), 0.15f)
            .SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
        tween.TweenProperty(playerContainer, "scale", new Vector2(1f, 1f), 0.2f).SetDelay(0.15f);

        tween.TweenProperty(moving, "position:y", movingTargetY, 0.4f)
            .SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);

        tween.TweenProperty(leaving, "position:y", leavingOriginalY + leavingOffset, 0.3f)
            .SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
        tween.TweenProperty(leaving, "modulate:a", 0f, 0.3f);

        tween.Chain().TweenCallback(Callable.From(() =>
        {
            moving.Position = new Vector2(moving.Position.X, movingOriginalY - leavingOffset);
            moving.Modulate = new Color(1, 1, 1, 0f);

            leaving.Position = new Vector2(leaving.Position.X, leavingOriginalY);
            leaving.Modulate = new Color(1, 1, 1, 1f);

            ComputeLeaderboard();
            displayedRank = currentRank;
            UpdateUI();

            Tween enterTween = CreateTween();
            enterTween.SetParallel(true);
            enterTween.TweenProperty(moving, "position:y", movingOriginalY, 0.3f)
                .SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
            enterTween.TweenProperty(moving, "modulate:a", 1f, 0.2f);
            enterTween.Chain().TweenCallback(Callable.From(() => { isAnimating = false; }));

            playerContainer.SelfModulate = Colors.White;
        }));
    }

    private void UpdateUI()
    {
        nextMoneyLabelRef.Text = double.IsNaN(nextMoneyCap) ? "-" : FormatMoney(nextMoneyCap);
        lastMoneyLabelRef.Text = double.IsNaN(lastMoneyCap) ? "-" : FormatMoney(lastMoneyCap);

        playerRankLabel.Text = "#" + currentRank;
        nexRankLabel.Text = currentRank > 1 ? "#" + (currentRank - 1) : "-";
        lastRankLabel.Text = currentRank < activeBotCount + 1 ? "#" + (currentRank + 1) : "-";
    }

    private string FormatMoney(double amount)
    {
        double absAmount = Math.Abs(amount);
        string sign = amount < 0 ? "-" : "";

        if (absAmount < 100_000)
        {
            return ((long)amount).ToString();
        }

        if (absAmount >= 1e15)
        {
            int exponent = (int)Math.Floor(Math.Log10(absAmount));
            double mantissa = absAmount / Math.Pow(10, exponent);
            return $"{sign}{mantissa.ToString("0.#", CultureInfo.InvariantCulture)}e{exponent}";
        }

        double divisor;
        string suffix;

        if (absAmount >= 1e12) { divisor = 1e12; suffix = "T"; }
        else if (absAmount >= 1e9) { divisor = 1e9; suffix = "B"; }
        else if (absAmount >= 1e6) { divisor = 1e6; suffix = "M"; }
        else { divisor = 1e3; suffix = "K"; }

        double shortValue = absAmount / divisor;

        string formattedNumber;
        if (shortValue >= 100)
            formattedNumber = Math.Floor(shortValue).ToString("0", CultureInfo.InvariantCulture);
        else if (shortValue >= 10)
            formattedNumber = (Math.Floor(shortValue * 10) / 10).ToString("0.#", CultureInfo.InvariantCulture);
        else
            formattedNumber = (Math.Floor(shortValue * 100) / 100).ToString("0.##", CultureInfo.InvariantCulture);

        return $"{sign}{formattedNumber}{suffix}";
    }

    public void RemovRanks(int pRankAmount)
    {
        if (pRankAmount <= 0 || activeBotCount <= 0) return;

        int toRemove = Math.Min(pRankAmount, activeBotCount);

        for (int r = 0; r < toRemove; r++)
        {
            int minIdx = 0;
            double minMoney = bots[0].Money;

            for (int i = 1; i < activeBotCount; i++)
            {
                if (bots[i].Money < minMoney)
                {
                    minMoney = bots[i].Money;
                    minIdx = i;
                }
            }

            int last = activeBotCount - 1;
            if (minIdx != last)
            {
                bots[minIdx] = bots[last];
            }

            activeBotCount--;
        }

        ComputeLeaderboard();
        if (!isAnimating)
            UpdateUI();
    }
}