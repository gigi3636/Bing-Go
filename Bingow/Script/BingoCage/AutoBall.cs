using Godot;
using System;
using System.Collections.Generic;

public partial class AutoBall : Upgrade
{

    [Export] private AnimatedSprite2D cageLeverAnim;
    [Export] private AnimatedSprite2D ballCagedAnim;
    [Export] private TextureRect redBingoCageRef;
    [Export] private CrankManager crankManager;

    [Export] private Button switcherButton;
    [Export] private AnimatedSprite2D switcherAnim;


    public const float BASE_TIME_BETWEEN_BALL = 1f;

    private int loopCount = 0;
    private const int TARGET_LOOPS = 5;

    private float timeBetweenBall;

    public event Action OnBallSpawnerTimeout;

    private bool isAutoCd;
    private bool isOnAutoMode =false;

    public override void _Ready()
    {
        upgradesLevelsAmount = new List<float> { 8f, 6f, 5f, 4f, 3f, 2f, 1f, 0.8f, 0.5f, };

        reactionTimeTimer = new Timer();
        reactionTimeTimer.WaitTime = BASE_TIME_BETWEEN_BALL;
        reactionTimeTimer.OneShot = false;
        AddChild(reactionTimeTimer);
        // when augment is bought : nextBallTimer.Start();

        switcherButton.Visible = isActive;

        cageLeverAnim.AnimationLooped += OnLoopFinished;



    }
    
    private void _on_switcher_button_pressed()
    {
        isOnAutoMode = !isOnAutoMode;

        if (isOnAutoMode)
        {
            switcherAnim.Play("On");

            if (isActive)
            {
                crankManager.AbordCrank();
                //reactionTimeTimer.Start();
                AnimateCage();
            }
        }
        else
        {
            switcherAnim.Play("Off");
            StopCage();
        }
    }

    private void OnLoopFinished()
    {
        if (!isAutoCd || !isOnAutoMode) return;

        loopCount++;

        if (loopCount >= TARGET_LOOPS)
        {

            OnBallSpawnerTimeout?.Invoke();
            isAutoCd = false;
            //cageLeverAnim.Stop();
            //ballCagedAnim.Stop();
            //redBingoCageRef.Visible = true;

            AnimateCage();

        }
    }

    public void AnimateCage()
    {
        isAutoCd = true;
        redBingoCageRef.Visible = false;

        loopCount = 0;

        string animName = cageLeverAnim.Animation;
        float fps = (float)cageLeverAnim.SpriteFrames.GetAnimationSpeed(animName);
        int frameCount = cageLeverAnim.SpriteFrames.GetFrameCount(animName);
        float baseAnimDuration = frameCount / fps;
        float requiredSpeedScale = (baseAnimDuration * TARGET_LOOPS) / currentReactionTime;

        cageLeverAnim.SpeedScale = requiredSpeedScale;
        ballCagedAnim.SpeedScale = requiredSpeedScale;

        cageLeverAnim.Play();
        ballCagedAnim.Play();
        AudioManager.Instance.PlaySfx("Crank", currentReactionTime);
        AudioManager.Instance.PlaySfx("Shake", currentReactionTime);

        reactionTimeTimer.Start(currentReactionTime);


    }

    private void StopCage()
    {
        cageLeverAnim.Stop();
        ballCagedAnim.Stop();
        AudioManager.Instance.StopAllSfx();

    }

    public override void UpdateUpgradeStatus(int pCurrentLevel)
    {
        base.UpdateUpgradeStatus(pCurrentLevel);

        switcherButton.Visible = isActive;

    }

    private void EmitSpawnBallSignal()
    {

    }
}
