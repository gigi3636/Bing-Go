using Godot;
using System;

public partial class PauseScreen : Control
{
	[Export] private SceneEvent sceneEvent;
	private void _on_menu_button_pressed()
	{
		Visible = true;
		PauseGame();

    }

	private void _on_resume_button_pressed()
	{
        Visible = false;
		RestarGame();
    }

	private void _on_leave_button_pressed()
	{
		GD.Print("leave");
		RestarGame();
        sceneEvent.EmitSceneRequest("Title");

    }

	public void PauseGame()
	{
		AudioManager.Instance.Pause();
		AudioManager.Instance.PauseMusic();
        GetTree().Paused = true;

    }

    public void RestarGame()
	{
		AudioManager.Instance.ReplayMusic();	
		AudioManager.Instance.Resume();	

        GetTree().Paused = false;

    }

}
