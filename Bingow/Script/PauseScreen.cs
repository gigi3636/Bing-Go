using Godot;
using System;

public partial class PauseScreen : Control
{
	[Export] private SceneEvent sceneEvent;
	private void _on_menu_button_pressed()
	{
		Visible = true;
		GetTree().Paused = true;


    }

	private void _on_resume_button_pressed()
	{
        Visible = false;
        GetTree().Paused = false;

    }

	private void _on_leave_button_pressed()
	{
		GD.Print("leave");
        GetTree().Paused = false;

        sceneEvent.EmitSceneRequest("Title");

    }

}
