using Godot;
using System;

public partial class AugmentCountdwon : Node
{
    private const float COUNTDOWN_TIME = 180;
    private const int ADITIONAL_BALL_AMOUNT = 10;
    [Export] private Label countdownLabelRef;
    [Export] private RunBallInventoryRes runBallInventory;


    private Timer countdownTimer;
    private Timer payoutTimer; 

    public Action OnAugment;

    public override void _Ready()
    {
        countdownTimer = new Timer();
        countdownTimer.WaitTime = COUNTDOWN_TIME;
        countdownTimer.OneShot = true;
        countdownTimer.Timeout += OnTimerTimeOut;
        AddChild(countdownTimer);


        StartCountdown();
    }

    public override void _Process(double delta)
    {
        if (countdownTimer.TimeLeft > 0.1f)
        {
            int lTtotalSeconds = Mathf.CeilToInt((float)countdownTimer.TimeLeft);

            int lMinutes = lTtotalSeconds / 60;
            int lSeconds = lTtotalSeconds % 60;

            countdownLabelRef.Text = $"{lMinutes:00}:{lSeconds:00}";
        }
        else
        {
            countdownLabelRef.Text = "00:00";
        }

    }

    public void OnTimerTimeOut()
    {
        StartCountdown();
        OnAugment?.Invoke();
        runBallInventory.ExpandRegistry(ADITIONAL_BALL_AMOUNT); 
    }


    public void StartCountdown()
    {
        countdownTimer?.Start();
    }
}