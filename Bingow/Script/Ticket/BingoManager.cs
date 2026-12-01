using Godot;
using System;
using System.Collections.Generic;
using System.Globalization;

public partial class BingoManager : Node2D
{
    [ExportGroup("References de Base")]
    [Export] private TextureButton bingoButtonRef;
    [Export] private Control bingoTextRef;
    [Export] private TicketFullScreen ticketFullScreenRef;
    [Export] private PlayerDataRes playerStatusRef;

    [ExportGroup("UI Compteur ")]
    [Export] private Control scoreHudContainerRef;
    [Export] private Label baseScoreLabelRef;
    [Export] private Label multScoreLabelRef;
    [Export] private Label totalScoreLabelRef;
    [Export] private Label floatingPopupTemplateRef;

    [ExportGroup("Particules")]
    [Export] private GpuParticles2D confettiParticlesRef;
    [Export] private GpuParticles2D cellBurstParticlesRef;

    [ExportGroup("Reglages Rythme & Juice")]
    [Export(PropertyHint.Range, "0.5,0.99,0.01")] private float stepSpeedDecay = 0.84f;
    [Export] private Color baseFlashColor = new Color(1.6f, 2.2f, 2.5f);
    [Export] private Color multFlashColor = new Color(2.8f, 1.0f, 1.8f);
    [Export] private Color totalFlashColor = new Color(2.8f, 2.5f, 0.8f);

    private Ticket currentTicketRef;
    private Tween _bingoPulseTween;

    private Vector2 _initialBaseLabelPos;
    private Vector2 _initialMultLabelPos;

    private readonly HashSet<Ticket> _scoringTickets = new();
    private Ticket _hudOwnerTicket;

    public override void _Ready()
    {
        ticketFullScreenRef.OnTicketUpdate += UpdateBingoButton;
        ticketFullScreenRef.OnTicketClose += StopParticles;
        TicketEventBus.OnBingoCalled += HandleBingoCall;

        if (scoreHudContainerRef != null)
            scoreHudContainerRef.Visible = false;

        if (floatingPopupTemplateRef != null)
            floatingPopupTemplateRef.Visible = false;

        if (bingoTextRef != null)
            bingoTextRef.Visible = false;

        if (baseScoreLabelRef != null)
            _initialBaseLabelPos = baseScoreLabelRef.Position;

        if (multScoreLabelRef != null)
            _initialMultLabelPos = multScoreLabelRef.Position;
    }

    public override void _ExitTree()
    {
        if (ticketFullScreenRef != null)
        {
            ticketFullScreenRef.OnTicketUpdate -= UpdateBingoButton;
            ticketFullScreenRef.OnTicketClose -= StopParticles;
        }

        TicketEventBus.OnBingoCalled -= HandleBingoCall;
        _scoringTickets.Clear();
        Engine.TimeScale = 1.0;
        base._ExitTree();
    }

    private bool IsTicketCurrentlyDisplayed(Ticket pTicket)
    {
        return pTicket != null
            && GodotObject.IsInstanceValid(pTicket)
            && ticketFullScreenRef != null
            && GodotObject.IsInstanceValid(ticketFullScreenRef)
            && ticketFullScreenRef.Visible
            && ticketFullScreenRef.CurrentTicket == pTicket;
    }

    private void SpawnFloatingPopup(Vector2 globalPos, string text, Color color, float scaleMultiplier, float durationMultiplier = 1f)
    {
        if (floatingPopupTemplateRef == null) return;

        Label popup = (Label)floatingPopupTemplateRef.Duplicate();
        AddChild(popup);

        popup.Visible = true;
        popup.TopLevel = true;
        popup.ZIndex = 456;
        popup.Text = text;
        popup.PivotOffset = popup.Size / 2f;
        popup.GlobalPosition = globalPos - (popup.Size / 2f);
        popup.Scale = Vector2.Zero;
        popup.RotationDegrees = (float)GD.RandRange(-14.0, 14.0);

        Vector2 targetPos = popup.GlobalPosition + new Vector2((float)GD.RandRange(-35.0, 35.0), -85f);

        Tween t = CreateTween();
        t.SetParallel(true);
        t.TweenProperty(popup, "scale", Vector2.One * scaleMultiplier, 0.18f * durationMultiplier)
         .SetTrans(Tween.TransitionType.Elastic)
         .SetEase(Tween.EaseType.Out);
        t.TweenProperty(popup, "global_position", targetPos, 0.55f * durationMultiplier)
         .SetTrans(Tween.TransitionType.Quint)
         .SetEase(Tween.EaseType.Out);
        t.TweenProperty(popup, "rotation_degrees", 0f, 0.25f * durationMultiplier)
         .SetTrans(Tween.TransitionType.Back)
         .SetEase(Tween.EaseType.Out);

        t.SetParallel(false);
        t.TweenProperty(popup, "scale", Vector2.Zero, 0.16f * durationMultiplier)
         .SetTrans(Tween.TransitionType.Back)
         .SetEase(Tween.EaseType.In);
        t.TweenCallback(Callable.From(popup.QueueFree));
    }

    private void PulseCounterLabel(Label label, float intensity, Color flashColor, float durationMultiplier = 1f)
    {
        if (label == null) return;
        label.PivotOffset = label.Size / 2f;
        label.Scale = Vector2.One * intensity;
        label.RotationDegrees = (float)GD.RandRange(-8.0, 8.0) * (intensity - 1.0f);
        label.Modulate = flashColor;

        Tween t = CreateTween();
        t.SetParallel(true);
        t.TweenProperty(label, "scale", Vector2.One, 0.32f * durationMultiplier)
         .SetTrans(Tween.TransitionType.Elastic)
         .SetEase(Tween.EaseType.Out);
        t.TweenProperty(label, "rotation_degrees", 0f, 0.32f * durationMultiplier)
         .SetTrans(Tween.TransitionType.Elastic)
         .SetEase(Tween.EaseType.Out);
        t.TweenProperty(label, "modulate", Colors.White, 0.25f * durationMultiplier);
    }

    private void PrepareHudForTicket(Ticket pTicket, int baseMoney, float mult, bool animated, float introTweenDuration = 0.28f)
    {
        if (scoreHudContainerRef == null) return;

        _hudOwnerTicket = pTicket;
        scoreHudContainerRef.Visible = true;

        if (baseScoreLabelRef != null)
        {
            baseScoreLabelRef.Visible = true;
            baseScoreLabelRef.Position = _initialBaseLabelPos;
            baseScoreLabelRef.Scale = Vector2.One;
            baseScoreLabelRef.Text = $"{FormatMoney(baseMoney)} $";
        }
        if (multScoreLabelRef != null)
        {
            multScoreLabelRef.Visible = true;
            multScoreLabelRef.Position = _initialMultLabelPos;
            multScoreLabelRef.Scale = Vector2.One;
            multScoreLabelRef.Text = $"x{mult:0.#}";
        }
        if (totalScoreLabelRef != null)
        {
            totalScoreLabelRef.Visible = false;
        }

        scoreHudContainerRef.PivotOffset = scoreHudContainerRef.Size / 2f;

        if (animated)
        {
            scoreHudContainerRef.Scale = Vector2.Zero;
            Tween hudIntro = CreateTween();
            hudIntro.TweenProperty(scoreHudContainerRef, "scale", Vector2.One, introTweenDuration)
                    .SetTrans(Tween.TransitionType.Back)
                    .SetEase(Tween.EaseType.Out);
        }
        else
        {
            scoreHudContainerRef.Scale = Vector2.One;
        }
    }

    private void ReleaseHudIfOwnedBy(Ticket pTicket)
    {
        if (_hudOwnerTicket != pTicket) return;

        _hudOwnerTicket = null;
        if (scoreHudContainerRef != null)
        {
            scoreHudContainerRef.Visible = false;
        }
    }

    public void UpdateBingoButton(Ticket pTicketRef)
    {
        currentTicketRef = pTicketRef;

        bool isThisTicketScoring = pTicketRef != null && _scoringTickets.Contains(pTicketRef);
        bool shouldShow = pTicketRef != null && pTicketRef.isCompleted && !isThisTicketScoring;

        bingoButtonRef.Disabled = isThisTicketScoring;

        bool wasVisible = bingoButtonRef.Visible;
        bingoButtonRef.Visible = shouldShow;
        if (bingoTextRef != null) bingoTextRef.Visible = shouldShow;

        if (shouldShow && !wasVisible)
        {
            TriggerBingoShowJuice(pTicketRef);
        }
        else if (!shouldShow)
        {
            _bingoPulseTween?.Kill();
            bingoButtonRef.Scale = Vector2.One;
            if (bingoTextRef != null) bingoTextRef.Scale = Vector2.One;
        }
    }

    private async void TriggerBingoShowJuice(Ticket pTargetTicket)
    {
        _bingoPulseTween?.Kill();
        AudioManager.Instance?.PlaySfx("CallIt");

        bingoButtonRef.PivotOffset = bingoButtonRef.Size / 2f;
        bingoButtonRef.Scale = Vector2.Zero;
        bingoButtonRef.RotationDegrees = -5f;

        if (bingoTextRef != null)
        {
            bingoTextRef.PivotOffset = bingoTextRef.Size / 2f;
            bingoTextRef.Scale = new Vector2(4.5f, 4.5f);
            bingoTextRef.Modulate = new Color(3f, 3f, 2f, 0f);
            bingoTextRef.RotationDegrees = 8f;
        }

        Engine.TimeScale = 0.08;
        await ToSignal(GetTree().CreateTimer(0.08f, true, false, true), SceneTreeTimer.SignalName.Timeout);
        Engine.TimeScale = 1.0;

        if (!IsTicketCurrentlyDisplayed(pTargetTicket) || _scoringTickets.Contains(pTargetTicket))
        {
            bingoButtonRef.Scale = Vector2.One;
            if (bingoTextRef != null) bingoTextRef.Scale = Vector2.One;
            return;
        }

        ShakeCamera2D.Instance?.AddTrauma(3.0f);

        if (confettiParticlesRef != null)
        {
            confettiParticlesRef.Restart();
            confettiParticlesRef.Emitting = true;
        }

        Tween introTween = CreateTween();
        introTween.SetParallel(true);

        if (bingoTextRef != null)
        {
            introTween.TweenProperty(bingoTextRef, "scale", Vector2.One, 0.4f)
                      .SetTrans(Tween.TransitionType.Bounce)
                      .SetEase(Tween.EaseType.Out);
            introTween.TweenProperty(bingoTextRef, "rotation_degrees", 0f, 0.35f)
                      .SetTrans(Tween.TransitionType.Back)
                      .SetEase(Tween.EaseType.Out);
            introTween.TweenProperty(bingoTextRef, "modulate", Colors.White, 0.2f);
        }

        introTween.TweenProperty(bingoButtonRef, "scale", Vector2.One, 0.45f)
                  .SetTrans(Tween.TransitionType.Elastic)
                  .SetEase(Tween.EaseType.Out)
                  .SetDelay(0.05f);
        introTween.TweenProperty(bingoButtonRef, "rotation_degrees", 0f, 0.45f)
                  .SetTrans(Tween.TransitionType.Elastic)
                  .SetEase(Tween.EaseType.Out)
                  .SetDelay(0.05f);

        introTween.Finished += StartIdleBingoPulse;
    }

    private void StartIdleBingoPulse()
    {
        if (!bingoButtonRef.Visible) return;
        _bingoPulseTween?.Kill();
        _bingoPulseTween = CreateTween().SetLoops();
        _bingoPulseTween.SetParallel(true);

        _bingoPulseTween.TweenProperty(bingoButtonRef, "scale", new Vector2(1.06f, 0.94f), 0.35f)
                        .SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.InOut);
        _bingoPulseTween.Chain().TweenProperty(bingoButtonRef, "scale", new Vector2(0.96f, 1.04f), 0.35f)
                        .SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.InOut);
    }

    private void _on_bingo_text_pressed()
    {
        HandleBingoCall(currentTicketRef);
    }

    public async void HandleBingoCall(Ticket pTicket, float pBingoDuration = 4f)
    {
        if (pTicket == null || !GodotObject.IsInstanceValid(pTicket)) return;
        if (_scoringTickets.Contains(pTicket)) return;

        _scoringTickets.Add(pTicket);

        try
        {
            if (pTicket.winningLineNumbers == null || pTicket.winningLineNumbers.Count == 0)
            {
                return;
            }

            List<int> lineNumbers = new List<int>(pTicket.winningLineNumbers);

            if (IsTicketCurrentlyDisplayed(pTicket))
            {
                bingoButtonRef.Disabled = true;
                _bingoPulseTween?.Kill();

                Tween clickTween = CreateTween();
                clickTween.SetParallel(true);

                clickTween.TweenProperty(bingoButtonRef, "scale", new Vector2(1.25f, 0.75f), 0.06f);
                clickTween.Chain().TweenProperty(bingoButtonRef, "scale", Vector2.Zero, 0.16f)
                          .SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.In);

                if (bingoTextRef != null)
                {
                    clickTween.Chain().TweenProperty(bingoTextRef, "scale", Vector2.Zero, 0.16f)
                              .SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.In);
                }

                clickTween.TweenCallback(Callable.From(() =>
                {
                    if (IsTicketCurrentlyDisplayed(pTicket))
                    {
                        bingoButtonRef.Visible = false;
                        if (bingoTextRef != null) bingoTextRef.Visible = false;
                    }
                }));
            }

            BingoRewardData lReward = new BingoRewardData { BaseMoney = 0, Multiplier = 1.0f };
            float lValuePerCell = pTicket.Value / (float)lineNumbers.Count;

            bool isLigneValide = true;
            foreach (int number in lineNumbers)
            {
                if (!pTicket.IsNumberValidAndStamped(number))
                {
                    isLigneValide = false;
                    break;
                }
            }

            if (!isLigneValide)
            {
                if (IsTicketCurrentlyDisplayed(pTicket))
                {
                    AudioManager.Instance?.PlaySfx("Wrong");

                    CanvasLayer flashLayer = new CanvasLayer { Layer = 100 };
                    ColorRect redFlash = new ColorRect
                    {
                        Color = new Color(1f, 0.1f, 0.1f, 0.55f),
                        MouseFilter = Control.MouseFilterEnum.Ignore
                    };
                    redFlash.SetAnchorsPreset(Control.LayoutPreset.FullRect);
                    flashLayer.AddChild(redFlash);
                    AddChild(flashLayer);

                    Tween flashTween = CreateTween();
                    flashTween.TweenProperty(redFlash, "color:a", 0f, 0.4f);
                    flashTween.TweenCallback(Callable.From(flashLayer.QueueFree));

                    Vector2 origPos = ticketFullScreenRef.Position;
                    float shakeOffset = 25f;
                    float dur = 0.06f;

                    Tween shakeTween = CreateTween();
                    shakeTween.TweenProperty(ticketFullScreenRef, "position:x", origPos.X - shakeOffset, dur);
                    shakeTween.TweenProperty(ticketFullScreenRef, "position:x", origPos.X + shakeOffset, dur);
                    shakeTween.TweenProperty(ticketFullScreenRef, "position:x", origPos.X - shakeOffset, dur);
                    shakeTween.TweenProperty(ticketFullScreenRef, "position:x", origPos.X + shakeOffset, dur);
                    shakeTween.TweenProperty(ticketFullScreenRef, "position:x", origPos.X, dur);

                    ShakeCamera2D.Instance?.AddDirectionalShake(Vector2.Left, 6f);
                }

                await ToSignal(GetTree().CreateTimer(0.4f), SceneTreeTimer.SignalName.Timeout);

                bool wasDisplayed = IsTicketCurrentlyDisplayed(pTicket);
                if (GodotObject.IsInstanceValid(pTicket))
                {
                    pTicket.DeleteTicket();
                }
                if (wasDisplayed)
                {
                    ticketFullScreenRef.CloseTicket();
                }

                return;
            }

            float totalDuration = Mathf.Max(0.1f, pBingoDuration);
            float introDuration = scoreHudContainerRef != null ? 0.18f : 0f;
            float slamDuration = 0.12f;
            float finalHitstopDuration = 0.09f;
            float totalHoldDuration = 0.65f;
            float hideHudDuration = 0.16f;
            float outroDuration = scoreHudContainerRef != null
                ? (slamDuration + finalHitstopDuration + totalHoldDuration + hideHudDuration)
                : 0f;

            float fixedScale = 1f;
            float fixedTotal = introDuration + outroDuration;
            if (fixedTotal > totalDuration * 0.45f && fixedTotal > 0f)
            {
                fixedScale = (totalDuration * 0.45f) / fixedTotal;
                introDuration *= fixedScale;
                slamDuration *= fixedScale;
                finalHitstopDuration *= fixedScale;
                totalHoldDuration *= fixedScale;
                hideHudDuration *= fixedScale;
                outroDuration = slamDuration + finalHitstopDuration + totalHoldDuration + hideHudDuration;
            }

            float loopBudget = Mathf.Max(0.05f, totalDuration - introDuration - outroDuration);

            var executionQueue = new List<(int Number, BallEffectRes Effect)>();

            for (int i = 0; i < lineNumbers.Count; i++)
            {
                int num = lineNumbers[i];
                BallEffectRes effect = pTicket.GetEffectOfNumber(num);
                bool hasEffect = effect != null && !(effect is BasicBall);

                executionQueue.Add((num, hasEffect ? effect : null));

                if (effect is RedoBall)
                {
                    for (int j = 0; j <= i; j++)
                    {
                        int replayNum = lineNumbers[j];
                        BallEffectRes replayEffect = pTicket.GetEffectOfNumber(replayNum);
                        bool hasReplayEffect = replayEffect != null && !(replayEffect is BasicBall) && !(replayEffect is RedoBall);

                        executionQueue.Add((replayNum, hasReplayEffect ? replayEffect : null));
                    }
                }
            }

            int totalSteps = 0;
            foreach (var step in executionQueue)
            {
                totalSteps += step.Effect != null ? 2 : 1;
            }

            float[] stepDurations = new float[totalSteps];
            float minRatio = 0.35f; 
            float minReadableStep = 0.055f; 

            float totalWeight = 0f;
            for (int i = 0; i < totalSteps; i++)
            {
                float t = totalSteps > 1 ? (float)i / (totalSteps - 1) : 0f;
                float w = Mathf.Lerp(1.0f, minRatio, t); 
                stepDurations[i] = w;
                totalWeight += w;
            }

            for (int i = 0; i < totalSteps; i++)
            {
                float duration = loopBudget * (stepDurations[i] / totalWeight);
                stepDurations[i] = Mathf.Max(minReadableStep, duration);
            }

            float maxStepDuration = stepDurations[0];
            float firstPopupScale = Mathf.Min(1.0f, maxStepDuration / 0.28f);

            if (scoreHudContainerRef != null)
            {
                if (IsTicketCurrentlyDisplayed(pTicket))
                {
                    PrepareHudForTicket(pTicket, 0, 1.0f, true, 0.28f * fixedScale);
                }

                await ToSignal(GetTree().CreateTimer(introDuration), SceneTreeTimer.SignalName.Timeout);
            }

            int stepIndex = 0;
            int comboStep = 0;
            int specialChainCount = 0;

            for (int i = 0; i < executionQueue.Count; i++)
            {
                if (!GodotObject.IsInstanceValid(pTicket)) return;

                int lCurrentNumber = executionQueue[i].Number;
                BallEffectRes lEffect = executionQueue[i].Effect;
                bool isRedo = lEffect is RedoBall;
                bool hasSpecialEffect = lEffect != null;

                float cellStepDuration = stepDurations[stepIndex++];
                float cellPopupScale = Mathf.Max(0.05f, firstPopupScale * (cellStepDuration / maxStepDuration));

                comboStep++;
                lReward.BaseMoney += lValuePerCell;
                int displayCellVal = Mathf.Max(1, Mathf.RoundToInt(lValuePerCell));
                int currentBaseTotal = Mathf.RoundToInt(lReward.BaseMoney);

                BingoCell cellNode = null;
                bool isCellValid = false;
                Vector2 cellCenter = Vector2.Zero;

                if (IsTicketCurrentlyDisplayed(pTicket))
                {
                    if (scoreHudContainerRef != null && (_hudOwnerTicket != pTicket || !scoreHudContainerRef.Visible))
                    {
                        PrepareHudForTicket(pTicket, currentBaseTotal, lReward.Multiplier, false);
                    }

                    cellNode = ticketFullScreenRef.GetCellByNumber(lCurrentNumber);
                    isCellValid = cellNode != null && GodotObject.IsInstanceValid(cellNode);

                    cellCenter = isCellValid
                        ? cellNode.GlobalPosition + (cellNode.Size / 2f)
                        : ticketFullScreenRef.GlobalPosition;

                    if (isCellValid)
                    {
                        cellNode.PlayScoringPop(false, comboStep);
                    }

                    if (baseScoreLabelRef != null)
                    {
                        baseScoreLabelRef.Text = $"{FormatMoney(currentBaseTotal)} $";
                        float baseScale = 1.25f + Mathf.Min(comboStep * 0.08f, 0.55f);
                        PulseCounterLabel(baseScoreLabelRef, baseScale, baseFlashColor, cellPopupScale);
                    }

                    SpawnFloatingPopup(cellCenter, $"+{FormatMoney(displayCellVal)} $", baseFlashColor, 1.0f + (comboStep * 0.06f), cellPopupScale);

                    if (cellBurstParticlesRef != null)
                    {
                        cellBurstParticlesRef.GlobalPosition = cellCenter;
                        cellBurstParticlesRef.Restart();
                        cellBurstParticlesRef.Emitting = true;
                    }

                    ShakeCamera2D.Instance?.AddTrauma(0.18f + Mathf.Min(comboStep * 0.05f, 0.35f));
                }
                else
                {
                    ReleaseHudIfOwnedBy(pTicket);
                }

                await ToSignal(GetTree().CreateTimer(cellStepDuration), SceneTreeTimer.SignalName.Timeout);

                if (hasSpecialEffect)
                {
                    specialChainCount++;
                    float prevMult = lReward.Multiplier;
                    lEffect.ApplyOnValidation(lReward);
                    float newMult = lReward.Multiplier;

                    float effectStepDuration = stepDurations[stepIndex++];
                    float effectPopupScale = Mathf.Max(0.05f, firstPopupScale * (effectStepDuration / maxStepDuration));
                    float pauseDuration = effectStepDuration * 0.25f;
                    float postEffectDelay = effectStepDuration - pauseDuration;

                    if (IsTicketCurrentlyDisplayed(pTicket))
                    {
                        Engine.TimeScale = 0.06;
                        await ToSignal(GetTree().CreateTimer(pauseDuration, true, false, true), SceneTreeTimer.SignalName.Timeout);
                        Engine.TimeScale = 1.0;

                        if (IsTicketCurrentlyDisplayed(pTicket))
                        {
                            if (isCellValid && GodotObject.IsInstanceValid(cellNode))
                            {
                                cellNode.PlayScoringPop(true, comboStep + specialChainCount * 2);
                            }

                            if (isRedo)
                            {
                                SpawnFloatingPopup(cellCenter + new Vector2(0, -25f), "REDO ↺", Colors.Cyan, 1.45f, effectPopupScale);
                            }
                            else
                            {
                                string effectPopupText = newMult > prevMult
                                    ? $"x{newMult:0.#} MULT!"
                                    : "BONUS!";

                                if (multScoreLabelRef != null)
                                {
                                    multScoreLabelRef.Text = $"x{newMult:0.#}";
                                    float multPulse = 1.55f + Mathf.Min(specialChainCount * 0.18f, 0.9f);
                                    PulseCounterLabel(multScoreLabelRef, multPulse, multFlashColor, effectPopupScale);
                                }

                                SpawnFloatingPopup(cellCenter + new Vector2(0, -25f), effectPopupText, multFlashColor, 1.35f + (specialChainCount * 0.12f), effectPopupScale);
                            }

                            if (cellBurstParticlesRef != null)
                            {
                                cellBurstParticlesRef.GlobalPosition = cellCenter;
                                cellBurstParticlesRef.Restart();
                                cellBurstParticlesRef.Emitting = true;
                            }

                            ShakeCamera2D.Instance?.AddTrauma(0.45f + Mathf.Min(specialChainCount * 0.15f, 0.5f));
                        }
                    }
                    else
                    {
                        await ToSignal(GetTree().CreateTimer(pauseDuration), SceneTreeTimer.SignalName.Timeout);
                    }

                    await ToSignal(GetTree().CreateTimer(postEffectDelay), SceneTreeTimer.SignalName.Timeout);
                }
            }

            int lFinalMoney = lReward.CalculateTotal();

            if (scoreHudContainerRef != null)
            {
                if (IsTicketCurrentlyDisplayed(pTicket))
                {
                    if (_hudOwnerTicket != pTicket || !scoreHudContainerRef.Visible)
                    {
                        PrepareHudForTicket(pTicket, Mathf.RoundToInt(lReward.BaseMoney), lReward.Multiplier, false);
                    }

                    if (baseScoreLabelRef != null && multScoreLabelRef != null)
                    {
                        float meetX = (_initialBaseLabelPos.X + _initialMultLabelPos.X) / 2f;
                        Tween slamTween = CreateTween();
                        slamTween.SetParallel(true);
                        slamTween.TweenProperty(baseScoreLabelRef, "position:x", meetX, slamDuration).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.In);
                        slamTween.TweenProperty(multScoreLabelRef, "position:x", meetX, slamDuration).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.In);
                        slamTween.TweenProperty(baseScoreLabelRef, "scale", Vector2.Zero, slamDuration);
                        slamTween.TweenProperty(multScoreLabelRef, "scale", Vector2.Zero, slamDuration);

                        await ToSignal(slamTween, Tween.SignalName.Finished);

                        if (_hudOwnerTicket == pTicket)
                        {
                            baseScoreLabelRef.Visible = false;
                            multScoreLabelRef.Visible = false;
                        }
                    }

                    if (IsTicketCurrentlyDisplayed(pTicket))
                    {
                        Engine.TimeScale = 0.05;
                        await ToSignal(GetTree().CreateTimer(finalHitstopDuration, true, false, true), SceneTreeTimer.SignalName.Timeout);
                        Engine.TimeScale = 1.0;

                        if (IsTicketCurrentlyDisplayed(pTicket))
                        {
                            if (totalScoreLabelRef != null)
                            {
                                totalScoreLabelRef.Visible = true;
                                totalScoreLabelRef.Text = $"+{FormatMoney(lFinalMoney)} $ !";
                                PulseCounterLabel(totalScoreLabelRef, 1.85f, totalFlashColor, fixedScale);
                            }

                            if (confettiParticlesRef != null)
                            {
                                confettiParticlesRef.Restart();
                                confettiParticlesRef.Emitting = true;
                            }

                            ShakeCamera2D.Instance?.AddTrauma(0.95f);
                            await ToSignal(GetTree().CreateTimer(totalHoldDuration), SceneTreeTimer.SignalName.Timeout);

                            if (IsTicketCurrentlyDisplayed(pTicket))
                            {
                                Tween hideHud = CreateTween();
                                hideHud.TweenProperty(scoreHudContainerRef, "scale", Vector2.Zero, hideHudDuration)
                                       .SetTrans(Tween.TransitionType.Back)
                                       .SetEase(Tween.EaseType.In);
                                await ToSignal(hideHud, Tween.SignalName.Finished);
                            }
                        }
                    }
                    else
                    {
                        await ToSignal(GetTree().CreateTimer(finalHitstopDuration + totalHoldDuration + hideHudDuration), SceneTreeTimer.SignalName.Timeout);
                    }
                }
                else
                {
                    ReleaseHudIfOwnedBy(pTicket);
                    await ToSignal(GetTree().CreateTimer(outroDuration), SceneTreeTimer.SignalName.Timeout);
                }

                ReleaseHudIfOwnedBy(pTicket);
            }

            Engine.TimeScale = 1.0;

            playerStatusRef.AddMoney(lFinalMoney);

            bool ticketWasOpen = IsTicketCurrentlyDisplayed(pTicket);
            if (GodotObject.IsInstanceValid(pTicket))
            {
                pTicket.DeleteTicket();
            }
            if (ticketWasOpen)
            {
                ticketFullScreenRef.CloseTicket();
            }
        }
        finally
        {
            _scoringTickets.Remove(pTicket);
            ReleaseHudIfOwnedBy(pTicket);

            if (IsTicketCurrentlyDisplayed(pTicket))
            {
                bingoButtonRef.Disabled = false;
                bingoButtonRef.Scale = Vector2.One;
                if (bingoTextRef != null) bingoTextRef.Scale = Vector2.One;
            }
        }
    }
    private void StopParticles()
    {
        if (confettiParticlesRef != null)
        {
            confettiParticlesRef.Restart();
            confettiParticlesRef.Emitting = false;
        }
        if (cellBurstParticlesRef != null)
        {
            cellBurstParticlesRef.Restart();
            cellBurstParticlesRef.Emitting = false;
        }

        _hudOwnerTicket = null;
        if (scoreHudContainerRef != null)
        {
            scoreHudContainerRef.Visible = false;
        }

        _bingoPulseTween?.Kill();
        if (bingoButtonRef != null) bingoButtonRef.Visible = false;
        if (bingoTextRef != null) bingoTextRef.Visible = false;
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
        {
            formattedNumber = Math.Floor(shortValue).ToString("0", CultureInfo.InvariantCulture);
        }
        else if (shortValue >= 10)
        {
            formattedNumber = (Math.Floor(shortValue * 10) / 10).ToString("0.#", CultureInfo.InvariantCulture);
        }
        else
        {
            formattedNumber = (Math.Floor(shortValue * 100) / 100).ToString("0.##", CultureInfo.InvariantCulture);
        }

        return $"{sign}{formattedNumber}{suffix}";
    }
}

public class BingoRewardData
{
    public float BaseMoney { get; set; }
    public float Multiplier { get; set; } = 1.0f;

    public int CalculateTotal()
    {
        return (int)(BaseMoney * Multiplier);
    }
}