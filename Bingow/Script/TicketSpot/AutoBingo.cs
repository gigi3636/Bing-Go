using Godot;
using System.Collections.Generic;

public partial class AutoBingo : Upgrade
{
    [Export] private AnimatedSprite2D autobingoAnim;
    public void Initialize()
    {
        upgradesLevelsAmount = new List<float> { 7f, 5f, 3f, 1f, 0.5f };
    }

    public void HandleTicketCompleted(Ticket pTicket)
    {
        if (!isActive) return;
        autobingoAnim.Frame = 1;

        Tween tween = CreateTween();

        tween.TweenProperty(autobingoAnim, "global_position", autobingoAnim.GlobalPosition, 1);
        tween.TweenCallback(Callable.From(() => autobingoAnim.Frame = 0));


        TicketEventBus.PublishBingoCalled(pTicket, currentReactionTime);
    }

    public override void UpdateUpgradeStatus(int pCurrentLevel)
    {
        base.UpdateUpgradeStatus(pCurrentLevel);

        if (isActive)
        {
            autobingoAnim.Frame = 0;
            autobingoAnim.Visible = true;
        }
    }
}
