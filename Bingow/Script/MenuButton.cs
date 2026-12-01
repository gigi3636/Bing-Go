using Godot;
using System;

public partial class MenuButton : Button
{
	[Export] AnimatedSprite2D spriteRef;


	private void _on_pressed()
	{
		spriteRef.Play("Press");
		AudioManager.Instance.PlaySfx("Bell");
	}

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
	{
	}
}
