using Godot;
using System.Collections.Generic;

public partial class PlayerDataSave
{
    public int credits { get;  set; } = 0;

    public Dictionary<EBallId, BallDataSave> ballInventory { get; set; } = new();

}

public class BallDataSave
{
    public EBallId ballEffect { get; set; }
    public bool isUnlocked { get; set; }
    public int ballLevel { get; set; }

    public BallDataSave() { }

    public BallDataSave(EBallId effect, bool unlocked, int level)
    {
        ballEffect = effect;
        isUnlocked = unlocked;
        ballLevel = level;
    }
}
