using Godot;
using System;
using System.Collections.Generic;

public partial class AutoStamper : Upgrade
{
    [Export] private AnimatedSprite2D autobingoAnim;

    public Ticket ticketContainer { get; private set; }
    private bool isMoving;
    private int currentNumberStamping;
    
    private Func<int, bool> checkNumberMethod; // CHech if the number stamping is still present in the cage
    private Func<List<int>> getActiveNumbersMethod;

    private Func<int, BallEffectRes> getBallEffectMethod; // return the effetc of the number stamped

    [Export] private AnimatedSprite2D scanAnim;


    public void SetNewTicket(Ticket pNewTicket)
    {
        reactionTimeTimer?.Stop();
        isMoving = false;
        ticketContainer = pNewTicket;
        VerifyBalls();
    }


    public void Initialize(Func<int, bool> pCheckMethod, Func<List<int>> pGetListMethod, Func<int, BallEffectRes> pGetEffectMethod)
    {
        upgradesLevelsAmount = new List<float> { 1f, 0.75f, 0.5f,0.3f,0.18f,0.10f };
        reactionTimeTimer = new Timer();
        reactionTimeTimer.OneShot = true;
        scanAnim.Visible = false;

        checkNumberMethod = pCheckMethod;
        getActiveNumbersMethod = pGetListMethod;
        reactionTimeTimer.Timeout += AutoStampNumber;
        getBallEffectMethod = pGetEffectMethod; 

        AddChild(reactionTimeTimer);


    }


    // Check if the new ball is in the grid  
    public void VerifyGrid(int pNumberToVerify)
    {
        if (!isActive) return; // if level 0 so locked
        if (ticketContainer == null) return;
        if (isMoving) return;
        if (ticketContainer.isCompleted) return;

        if (ticketContainer.GetTicketNumbers().Contains(pNumberToVerify))
        {
            if (!ticketContainer.IsNumberStamped(pNumberToVerify))
            {
                AutoStamp(pNumberToVerify);
            }
        }
    }

    private void AutoStamp(int pNumberToStamp)
    {
        currentNumberStamping = pNumberToStamp;
        isMoving = true;
        // STart animation of stamping

        reactionTimeTimer.Start();
    }


    private void AutoStampNumber()
    {
        if (!isActive
            || ticketContainer == null
            || !GodotObject.IsInstanceValid(ticketContainer)
            || ticketContainer.isCompleted)
        {
            isMoving = false;
            return;
        }

        if (ticketContainer.isMoving)
        {
            reactionTimeTimer.Start();
            return;
        }

        if (checkNumberMethod(currentNumberStamping))
        {
            BallEffectRes lCurrentEffect = getBallEffectMethod(currentNumberStamping);
            ticketContainer.UpdateStampedNumber(currentNumberStamping, true, lCurrentEffect, true);
            TicketEventBus.UpdateAutoStampedTicket();
        }

        isMoving = false;

        if (!ticketContainer.isCompleted)
        {
            VerifyBalls();
        }
    }



    private void VerifyBalls()
    {
        if (ticketContainer == null || ticketContainer.isCompleted) return;

        foreach (int lBallNumber in getActiveNumbersMethod())
        {
            VerifyGrid(lBallNumber);
            if (isMoving) break;
        }
    }

    public override void UpdateUpgradeStatus(int pCurrentLevel)
    {
        base.UpdateUpgradeStatus(pCurrentLevel);

        if (isActive)
        {
            scanAnim.Play();
            scanAnim.Visible = true;
            autobingoAnim.Frame = 0;
            autobingoAnim.Visible = true;

        }
    }

}
