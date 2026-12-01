using Godot;
using System;

public partial class SceneEvent : Resource
{
    public event Action<string> OnSceneRequested;

    public void EmitSceneRequest(string pSceneName)
    {
        OnSceneRequested?.Invoke(pSceneName);
    }
}
