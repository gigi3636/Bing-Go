using Godot;
using System;

public partial class TicketShopItem : Node
{
    [Export] private TicketData ticketRef;
        
    [Export] private TextureRect ticketVisualRef;
    [Export] private Label ticketNameRef;
    [Export] private Label tikcetPriceRef;
    [Export] private TicketShoptButton buyButtonRef;
    [Export] private TextureRect lockIcon;

    public override void _Ready()
    {
        ticketVisualRef.Texture = ticketRef.TicketTableVisual;
        ticketNameRef.Text = ticketRef.TicketName;
        tikcetPriceRef.Text =  $"{ ticketRef.Cost.ToString() + " $" }";

        buyButtonRef.Initialize(ticketRef);
        UpdateTicket(100);
    }

    public void UpdateTicket(int pBallAmount)
    {

        if (pBallAmount >= ticketRef.Column * ticketRef.Row )
        {
            Color lColor = ticketNameRef.Modulate;
            lColor.A = 1;

            ticketNameRef.Modulate = lColor;
            tikcetPriceRef.Modulate = lColor;
            buyButtonRef.Visible = true;
            ticketVisualRef.Modulate = Colors.White;
            lockIcon.Visible = false;
        }
        else
        {

            Color lColor = ticketNameRef.Modulate;
            lColor.A = 0;

            ticketNameRef.Modulate = lColor;
            tikcetPriceRef.Modulate = lColor;
            buyButtonRef.Visible = false;

            ticketVisualRef.Modulate = Color.Color8(13,13,13);
            lockIcon.Visible = true;

        }
    }
}
