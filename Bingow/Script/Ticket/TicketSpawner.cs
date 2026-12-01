using Godot;
using System;

public partial class TicketSpawner : Node
{
    [Export] private Node2D ticketContainerRef;
    [Export] private RunBallInventoryRes runBallInventory;
    [Export] private Marker2D printerPos;
    public event Action<Ticket> OnTicketAdded;

    public override void _Ready()
    {
        TicketEventBus.OnTicketRequested += SpawnTicket;
    }

    public void SpawnTicket(TicketData pTicketDataToSpawn, bool pIsPrintend)
    {
        Ticket lNewTicket = (Ticket)pTicketDataToSpawn.TicketScene.Instantiate();
        ticketContainerRef.AddChild(lNewTicket);

        lNewTicket.Initialize(pTicketDataToSpawn, runBallInventory.ballDataRegistry.Count - 1);
        AnimNewTicket(lNewTicket, pIsPrintend);
    }

    private void AnimNewTicket(Ticket pNewTicket, bool pIsPrintend)
    {
        Vector2 baseScale = pNewTicket.Scale;
        Vector2 finalPosition = ticketContainerRef.GlobalPosition;
        Vector2 startPosition = pIsPrintend
            ? printerPos.GlobalPosition
            : new Vector2(-200, finalPosition.Y);

        pNewTicket.GlobalPosition = startPosition;

        float startRotation = (float)GD.RandRange(-Mathf.Pi, Mathf.Pi);
        float finalRotation = (float)GD.RandRange(-0.30f, 0.30f);

        pNewTicket.Rotation = startRotation;
        pNewTicket.Scale = baseScale * 1.2f;

        float animDuration = 0.35f;

        Tween tween = CreateTween();
        tween.SetParallel(true);

        tween.TweenProperty(pNewTicket, "global_position", finalPosition, animDuration)
             .SetTrans(Tween.TransitionType.Cubic)
             .SetEase(Tween.EaseType.Out);

        tween.TweenProperty(pNewTicket, "rotation", finalRotation, animDuration)
             .SetTrans(Tween.TransitionType.Cubic)
             .SetEase(Tween.EaseType.Out);

        tween.TweenProperty(pNewTicket, "scale", baseScale, animDuration)
             .SetTrans(Tween.TransitionType.Cubic)
             .SetEase(Tween.EaseType.Out);

        tween.Finished += () =>
        {
            if (IsInstanceValid(pNewTicket))
            {
                OnTicketAdded?.Invoke(pNewTicket);
            }
        };
    }

    public override void _ExitTree()
    {
        TicketEventBus.OnTicketRequested -= SpawnTicket;
    }
}