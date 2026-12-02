using Godot;

public partial class GameOver : Control
{
	[Export] private PlayerDataRes playerDataSave;
    [Export] private SceneEvent sceneEvent;
    [Export] private SaveEvent saveEvent;

    [Export] private Label gameOverText;
	[Export] private Label creditText;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Visible =false;
	}

	public void CallGameOver(int pRoundSurvived, int pPlayerRank)
	{
        playerDataSave.playerDataSave.credits += pRoundSurvived;
        saveEvent.EmitSave();
        Visible = true;
        GetTree().Paused = true;

		gameOverText.Text = $"Disqualified , you finished at {pPlayerRank} ";
        creditText.Text = $"+{pRoundSurvived} c";
        Visible = true;

    }


    private void _on_leave_button_pressed()
    {
        GD.Print("leave");

        GetTree().Paused = false;

        sceneEvent.EmitSceneRequest("Title");

    }

    public override void _ExitTree()
    {
        Visible = false;
        GetTree().Paused = false;
    }
}
