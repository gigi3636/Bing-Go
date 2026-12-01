using Godot;

[GlobalClass]
public abstract partial class BallEffectRes : Resource
{
    // called when a number is stamped
    public abstract void ApplyOnStamp(Ticket ticketRef, int cellNumber);

    // called when the bingo is calculated
    public abstract void ApplyOnValidation(BingoRewardData rewardData);
}