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
    [Export] private double firstTicketValue = 15.0;
    [Export] private double initialDelaySeconds = 10.0;
    [Export] private double roundDurationSeconds = 180.0;
    [Export] private double luckVariance = 0.25;
    [Export] private double spreadPerRound = 1.15;
    [Export] private float drawIntervalMin = 2.0f;
    [Export] private float drawIntervalMax = 5.5f;
    [Export] private float baseWinChance = 0.35f;
    [Export] private float critChance = 0.08f;

    private const int PLAYER_NUMBER = RankingCheck.PLAYER_START;
    private const int BOT_COUNT = PLAYER_NUMBER - 1;

    private struct BotState
    {
        public double TotalGenerated;
        public double HomeRound;
        public double LuckFactor;
        public double DrawTimer;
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

    private double GetRoundsElapsed(double totalSeconds)
    {
        if (totalSeconds <= initialDelaySeconds) return 0.0;

        if (totalSeconds <= roundDurationSeconds)
        {
            double activeFirstRound = Math.Max(1.0, roundDurationSeconds - initialDelaySeconds);
            return (totalSeconds - initialDelaySeconds) / activeFirstRound;
        }

        return 1.0 + (totalSeconds - roundDurationSeconds) / roundDurationSeconds;
    }

    private double GetBaseCurveValue(double roundsElapsed)
    {
        if (roundsElapsed <= 0.0) return 0.0;

        double[] targets = rankingCheck.RoundTargetMoney;
        int count = targets.Length;
        if (count == 0) return 0.0;

        if (roundsElapsed <= 1.0)
        {
            return targets[0] * Math.Pow(roundsElapsed, 1.35);
        }

        int upperIndex = (int)Math.Ceiling(roundsElapsed) - 1;
        if (upperIndex < count)
        {
            int lowerIndex = upperIndex - 1;
            double frac = roundsElapsed - (lowerIndex + 1);
            double prev = targets[lowerIndex];
            double next = targets[upperIndex];
            return prev * Math.Pow(next / Math.Max(1.0, prev), frac);
        }

        double last = targets[count - 1];
        double beforeLast = count >= 2 ? targets[count - 2] : Math.Max(1.0, last * 0.2);
        double extraRounds = roundsElapsed - count;
        return last * Math.Pow(last / Math.Max(1.0, beforeLast), extraRounds);
    }

    private double GetExpectedMoney(double homeRound, double roundsElapsed)
    {
        double baseVal = GetBaseCurveValue(roundsElapsed);
        if (baseVal <= 0.0) return 0.0;

        return baseVal * Math.Pow(spreadPerRound, homeRound - roundsElapsed);
    }

    private double SnapBingoPayout(double amount, double roundsElapsed)
    {
        if (amount <= firstTicketValue) return firstTicketValue;

        if (roundsElapsed < 0.6 || amount < firstTicketValue * 10.0)
        {
            double mult = Math.Max(1.0, Math.Round(amount / firstTicketValue));
            return mult * firstTicketValue;
        }

        if (amount < 1000.0)
        {
            double step = amount < 500.0 ? 25.0 : 50.0;
            return Math.Max(step, Math.Round(amount / step) * step);
        }

        double magnitude = Math.Pow(10.0, Math.Floor(Math.Log10(amount)) - 1.0);
        double snap = magnitude * 0.5;
        return Math.Max(snap, Math.Round(amount / snap) * snap);
    }

    private void GenerateBots(int seed)
    {
        var rng = new RandomNumberGenerator();
        int[] cutoffs = rankingCheck.RoundCutoffs;
        double[] targets = rankingCheck.RoundTargetMoney;
        int rounds = Math.Min(cutoffs.Length, targets.Length);

        int[] gateIdx = new int[rounds];
        for (int r = 0; r < rounds; r++)
        {
            gateIdx[r] = Math.Clamp(cutoffs[r] - 1, 0, BOT_COUNT - 1);
        }

        double initialRounds = GetRoundsElapsed(elapsedSeconds);

        for (int i = 0; i < BOT_COUNT; i++)
        {
            rng.Seed = (ulong)seed * 1000UL + (ulong)i;

            double homeRound;
            if (i >= gateIdx[0])
            {
                int span = (BOT_COUNT - 1) - gateIdx[0];
                double t = span > 0 ? (double)(i - gateIdx[0]) / span : 0.0;
                homeRound = 1.0 - t * 2.5;
            }
            else if (i <= gateIdx[rounds - 1])
            {
                homeRound = rounds;
            }
            else
            {
                homeRound = 1.0;
                for (int r = 0; r < rounds - 1; r++)
                {
                    if (i <= gateIdx[r] && i >= gateIdx[r + 1])
                    {
                        int span = gateIdx[r] - gateIdx[r + 1];
                        double t = span > 0 ? (double)(gateIdx[r] - i) / span : 0.0;
                        homeRound = (r + 1) + t;
                        break;
                    }
                }
            }

            double luck = 1.0 + rng.RandfRange((float)-luckVariance, (float)luckVariance);
            double initialGenerated = 0.0;

            if (elapsedSeconds > initialDelaySeconds)
            {
                double expected = GetExpectedMoney(homeRound, initialRounds) * luck;
                if (expected >= firstTicketValue * 0.75)
                {
                    initialGenerated = SnapBingoPayout(expected, initialRounds);
                }
            }

            double firstTimer = elapsedSeconds < initialDelaySeconds
                ? (initialDelaySeconds - elapsedSeconds) + rng.RandfRange(0.2f, 4.5f)
                : rng.RandfRange(drawIntervalMin * 0.3f, drawIntervalMax);

            bots[i] = new BotState
            {
                TotalGenerated = initialGenerated,
                HomeRound = homeRound,
                LuckFactor = luck,
                DrawTimer = firstTimer
            };
        }
    }

    private void SimulateBots(double delta)
    {
        elapsedSeconds += delta;

        if (elapsedSeconds < initialDelaySeconds) return;

        double roundsElapsed = GetRoundsElapsed(elapsedSeconds);

        for (int i = 0; i < activeBotCount; i++)
        {
            ref BotState bot = ref bots[i];

            bot.DrawTimer -= delta;
            if (bot.DrawTimer > 0.0) continue;

            bot.DrawTimer = simRng.RandfRange(drawIntervalMin, drawIntervalMax);

            double expected = GetExpectedMoney(bot.HomeRound, roundsElapsed) * bot.LuckFactor;

            if (bot.TotalGenerated <= 0.0)
            {
                double firstWinChance = Math.Clamp(baseWinChance * bot.LuckFactor * bot.LuckFactor, 0.10, 0.70);
                if (expected > firstTicketValue * 1.5)
                {
                    firstWinChance = Math.Min(0.85, firstWinChance + 0.25);
                }

                if (simRng.Randf() < firstWinChance)
                {
                    bot.TotalGenerated += firstTicketValue;
                }

                continue;
            }

            bool behind = bot.TotalGenerated < expected;
            double winChance = behind
                ? Math.Clamp(baseWinChance * 1.45 * bot.LuckFactor, 0.25, 0.85)
                : Math.Clamp(baseWinChance * 0.25 * bot.LuckFactor, 0.04, 0.22);

            if (simRng.Randf() >= winChance) continue;

            double rawPayout;
            if (behind)
            {
                double deficit = expected - bot.TotalGenerated;
                double baseStep = Math.Max(firstTicketValue, deficit * 0.45);
                double tierRoll = simRng.Randf();

                if (tierRoll < critChance)
                {
                    rawPayout = baseStep * simRng.RandfRange(1.6f, 2.5f);
                }
                else if (tierRoll < 0.38)
                {
                    rawPayout = baseStep * simRng.RandfRange(0.85f, 1.25f);
                }
                else
                {
                    rawPayout = baseStep * simRng.RandfRange(0.35f, 0.75f);
                }
            }
            else
            {
                double baseStep = Math.Max(firstTicketValue, expected * 0.08);
                double mult = simRng.Randf() < critChance
                    ? simRng.RandfRange(1.4f, 2.1f)
                    : simRng.RandfRange(0.45f, 0.95f);
                rawPayout = baseStep * mult;
            }

            bot.TotalGenerated += SnapBingoPayout(rawPayout, roundsElapsed);
        }
    }

    private void ComputeLeaderboard()
    {
        double money = playerStatusRes.playerTotalMoney;

        int botsAbove = 0;
        double closestAbove = double.MaxValue;
        double closestBelow = double.MinValue;

        for (int i = 0; i < activeBotCount; i++)
        {
            double v = Math.Round(bots[i].TotalGenerated);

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
        nextMoneyLabelRef.Text = double.IsNaN(nextMoneyCap) ? "-" : $"{FormatMoney(nextMoneyCap)} $";
        lastMoneyLabelRef.Text = double.IsNaN(lastMoneyCap) ? "-" : $"{FormatMoney(lastMoneyCap)} $";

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
            double minMoney = bots[0].TotalGenerated;

            for (int i = 1; i < activeBotCount; i++)
            {
                if (bots[i].TotalGenerated < minMoney)
                {
                    minMoney = bots[i].TotalGenerated;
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