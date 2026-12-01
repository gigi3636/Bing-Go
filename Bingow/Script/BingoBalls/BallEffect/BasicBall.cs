using Godot;

[GlobalClass]
public partial class BasicBall : BallEffectRes
{
    public override void ApplyOnStamp(Ticket ticketRef, int cellNumber)
    { 
    
    }

    // called when the bingo is calculated
    public override void ApplyOnValidation(BingoRewardData rewardData)
    {
    }
}