using Godot;
using System;

public partial class TicketShoptContainer : GridContainer
{
    
    public void UpdateTicket(int pBallAmount)
    {
        foreach (TicketShopItem lTicket in GetChildren())
        {
            lTicket.UpdateTicket(pBallAmount);
        }
    }
}
