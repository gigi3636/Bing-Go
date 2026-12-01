using Godot;

public partial class GameOver : Control
{
	[Export] private PlayerDataRes playerDataSave;
	[Export] private Label gameOverText;
	[Export] private Label creditText;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Visible =false;
	}

	public void CallGameOver(int pRoundSurvived, int pPlayerRank)
	{
        Visible = true;
        GetTree().Paused = true;

        playerDataSave.playerDataSave.credits += pRoundSurvived;
		gameOverText.Text = $"Disqualified , you finished at {pPlayerRank} ";
        creditText.Text = $"+{pRoundSurvived} c";
        Visible = true;

    }

    public override void _ExitTree()
    {
        Visible = false;
        GetTree().Paused = false;
    }
}
