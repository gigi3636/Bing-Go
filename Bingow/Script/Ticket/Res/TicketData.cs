using Godot;

[GlobalClass]

// Resource of every Ticket
public partial class TicketData : Resource
{
    [Export] public int Cost { get; private set; } = 1;
    [Export] public int Value { get; private set; } = 5;
    [Export] public int Column { get; private set; } = 5;
    [Export] public int Row { get; private set; } = 5;
    [Export] public float TimeToPrint { get; private set; } = 5f;
    [Export] public int SizeLevel { get; private set; } = 1; // Level requiered for the spot to be allowed to set this ticket 
    [Export] public string TicketName { get; private set; } = "Ticket 3x3"; // Level requiered for the spot to be allowed to set this ticket 
    [Export] public Vector2 GridDisplayPosition { get; private set; } // Starting point (X, Y)
    [Export] public int CellScale { get; private set; }
    [Export] public int CellSize { get; private set; } = 45;
    [Export] public int CellSeparation { get; private set; } = 5;



    [Export] public PackedScene TicketScene { get; private set; }

    [Export] public Texture2D TicketTableVisual { get; private set; }
    [Export] public Texture2D TicketFullVisual { get; private set; }

    [Export] public PackedScene CellScene { get; private set; }

}