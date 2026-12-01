using Godot;
using System;

public partial class TicketMoover : Node2D
{
    [Export] private TicketQueu ticketQueuRef;
    [Export] private Shake shakeRef;

    private bool isTicketMooving;
    private Ticket ticketToMooveRef;
    private float ticketInitialRotation;

    private TicketSpot ticketSpotAvailableRef;


    public override void _Ready()
    {

        TicketEventBus.OnFreeTicketSpotEnter += SetAvailableTicketSpot;
        TicketEventBus.OnFreeTicketSpotExit += ExitTicketSpot;
    }
    public override void _ExitTree()
    {

        TicketEventBus.OnFreeTicketSpotEnter -= SetAvailableTicketSpot;
        TicketEventBus.OnFreeTicketSpotExit -= ExitTicketSpot;
    }

    private void _on_texture_button_button_down()
    {
        isTicketMooving = true;
        ticketToMooveRef = ticketQueuRef.GetTicketFromQueu();
        ticketInitialRotation = ticketToMooveRef.Rotation;

        Tween lTween = CreateTween();

        lTween.SetParallel(true);
        lTween.TweenProperty(ticketToMooveRef, "rotation", 0, 0.3);
    }

    private void _on_texture_button_mouse_entered()
    {
        if (isTicketMooving) return;
        Ticket topTicket = ticketQueuRef.GetTicketFromQueu();
        if (topTicket != null)
        {
            Shake ticketShake = topTicket.GetNode<Shake>("Shake");
            ticketShake?.StartShake();
        }
    }

    private void _on_texture_button_mouse_exited()
    {
        if (isTicketMooving) return;

        Ticket topTicket = ticketQueuRef.GetTicketFromQueu();
        if (topTicket != null)
        {
            Shake ticketShake = topTicket.GetNode<Shake>("Shake");
            ticketShake?.StopShake();
        }
    }


    private void _on_texture_button_button_up()
    {
        // CHECK IF THE TICKET IS IN A TICKET SPOT FREE

        if (ticketSpotAvailableRef != null && ticketSpotAvailableRef.isTicketSizeAllowed(ticketToMooveRef.sizeLevel))
        {

            ticketSpotAvailableRef.SetNewTicket(ticketToMooveRef, false);
            //ticketToMooveRef.GlobalPosition = ticketSpotAvailableRef.GlobalPosition;
            //ticketToMooveRef.Scale = new Vector2(0.10f, 0.10f);
            ticketQueuRef.RemoveTicketFromQueu();
        }
        else
        {
            ResteTicketPosition();
        }

        isTicketMooving = false;
        ticketSpotAvailableRef = null;
        
    }

    private void ResteTicketPosition()
    {
        Tween lTween = CreateTween();

        lTween.SetParallel(true);
        lTween.TweenProperty(ticketToMooveRef, "global_position", GlobalPosition, 0.3);
        lTween.TweenProperty(ticketToMooveRef, "rotation", ticketInitialRotation, 0.3);


    }

    public void SetAvailableTicketSpot(TicketSpot pTicketSpot)
    {

        ticketSpotAvailableRef = pTicketSpot;
    }

    public void ExitTicketSpot(TicketSpot pTicketSpot)
    {
        if (pTicketSpot != ticketSpotAvailableRef) return;

        ticketSpotAvailableRef = null;
    }

    public override void _Process(double delta)
    {
        if (isTicketMooving)
        {
            ticketToMooveRef.GlobalPosition = GetGlobalMousePosition();
        }
    }


}
