using Godot;
using System;
using System.Collections.Generic;

public partial class BasicTicket : Ticket
{

    private RandomNumberGenerator rand = new RandomNumberGenerator();

    public override void SetupTicket(int pHigherNumber)
    {
        GD.Print("setup");
        ticketNumbers = new List<int>();

        for (int y = 0; y < row; y++)
        { 
            for (int x = 0; x  < column; x++)
            {
                int lCellNumber = rand.RandiRange(0, pHigherNumber);

                while (ticketNumbers.Contains(lCellNumber)) lCellNumber = rand.RandiRange(0, pHigherNumber);

                ticketNumbers.Add(lCellNumber);
            }
        }

    }
}
