using Godot;
using System;

public partial class RankingCheck : Node
{
    [Export] private PlayerDataRes playerData;
    [Export] private AugmentCountdwon augmentCountdwon;
    [Export] private MoneyRanking moneyRanking;
    [Export] private GameOver gameOverRef;
    [Export] private RichTextLabel rankLimit;

    [ExportGroup("Paliers par round")]
    [Export]
    public int[] RoundCutoffs { get; private set; } =
        { 80, 60, 45, 30, 20, 12, 6, 3, 2, 1 };

    [Export]
    public double[] RoundTargetMoney { get; private set; } =
        { 160, 450, 1800, 8500, 40000, 190000, 900000, 4500000, 22000000, 110000000 };

    public const int PLAYER_START = 100;

    public event Action OnRoundSurvived;
    public event Action<int> OnRemoveRank;
    public event Action OnVictory;

    private int currentRoundIndex;
    private int previousLimit;
    private int playerLimit;

    public override void _Ready()
    {
        augmentCountdwon.OnAugment += CheckLoose;

        currentRoundIndex = 0;
        previousLimit = PLAYER_START;
        UpdateLimit();
    }

    public override void _ExitTree()
    {
        augmentCountdwon.OnAugment -= CheckLoose;
    }

    private void UpdateLimit()
    {
        playerLimit = RoundCutoffs[currentRoundIndex];
        rankLimit.Text = $"Top [color=red]{playerLimit}[/color]";
    }

    private void CheckLoose()
    {
        if (moneyRanking.currentRank > playerLimit)
        {
            gameOverRef.CallGameOver(currentRoundIndex + 1, moneyRanking.currentRank);
            return;
        }

        int removedCount = previousLimit - playerLimit;
        previousLimit = playerLimit;
        currentRoundIndex++;

        OnRoundSurvived?.Invoke();
        OnRemoveRank?.Invoke(removedCount);

        if (currentRoundIndex >= RoundCutoffs.Length)
        {
            rankLimit.Text = "[color=gold]Top 1 ![/color]";
            OnVictory?.Invoke();
        }
        else
        {
            UpdateLimit();
        }
    }
}