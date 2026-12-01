using Godot;
using System;

public partial class SaveEvent : Resource
{
    public event Action OnSave;

    public void EmitSave()
    {
        OnSave?.Invoke();
    }
}
