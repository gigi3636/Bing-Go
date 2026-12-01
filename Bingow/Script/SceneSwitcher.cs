using Godot;
using System;

public partial class SceneSwitcher : Node2D
{
    [Export] private SceneEvent sceneEvent;



    private void _on_button_pressed()
    {
        sceneEvent.EmitSceneRequest("Game");
    }
}
