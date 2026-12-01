using Godot;
using System;
using Godot.Collections;
public partial class ScreenManager : Node2D
{

	[Export] private  Dictionary<string, PackedScene> SceneRegistery { get; set; } = new Dictionary<string, PackedScene>();
	[Export] private  Node2D SceneContainer;

	[Export] private SceneEvent sceneEvent;


    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
	{
        sceneEvent.OnSceneRequested += LoadScene;

    }
    public override void _ExitTree()
	{
        sceneEvent.OnSceneRequested -= LoadScene;

    }


    private void LoadScene(string pSceneName)
    {
        Control lScene = (Control)SceneRegistery[pSceneName].Instantiate();

        foreach (var scene in SceneContainer.GetChildren())
        {
            scene.QueueFree();
        }

        SceneContainer.AddChild(lScene); 
        
    }
}
