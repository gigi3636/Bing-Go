using Godot;

[GlobalClass]

public partial class MultiplierBall : BallEffectRes
{
    [Export] private int amount;


    public override void ApplyOnStamp(Ticket ticketRef, int cellNumber)
    { }

    // called when the bingo is calculated
    public override void ApplyOnValidation(BingoRewardData rewardData)
    {
        rewardData.Multiplier += amount;
    }
}