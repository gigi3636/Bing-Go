using Godot;
using System;

public partial class TicketEventBus : Node
{
    // Signal to spawn a new ticket
    public static event Action<TicketData, bool> OnTicketRequested;

    public static event Action<Ticket> OnTicketOpened;

    public static event Action<TicketSpot> OnFreeTicketSpotEnter;

    public static event Action OnTicketAutoStamped;
    // Dans TicketEventBus.cs
    public static Action<TicketSpot> OnFreeTicketSpotExit; 
    public static event Action OnUpgradeBought;
    public static event Action<Ticket, float> OnBingoCalled;



    public static void PublishTicketRequested(TicketData pTicketData, bool pIsPrinted)
    {
        OnTicketRequested?.Invoke(pTicketData, pIsPrinted);
    }

    public static void OpenTicket(Ticket pTicket)
    {
        OnTicketOpened?.Invoke(pTicket);
    }

    public static void EnterFreeTikcetSpot(TicketSpot pTicketSpot)
    {
        OnFreeTicketSpotEnter?.Invoke(pTicketSpot);
    }

    public static void ExitTikcetSpot(TicketSpot pTicketSpot)
    {
        OnFreeTicketSpotExit?.Invoke(pTicketSpot);
    }

    public static void UpdateAutoStampedTicket()
    {
        OnTicketAutoStamped?.Invoke();
    }

    public static void UpdateUpgradesStatus()
    {
        OnUpgradeBought?.Invoke();
    }

    public static void PublishBingoCalled(Ticket pTicket, float pBingoDuration)
    {
        OnBingoCalled?.Invoke(pTicket, pBingoDuration);
    }
}
