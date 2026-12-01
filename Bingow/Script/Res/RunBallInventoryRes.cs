using Godot;
using System;
using System.Collections.Generic;
using System.Linq; 

public partial class RunBallInventoryRes : Resource
{
    [Export] private Texture2D basicBallTexture;

    public Dictionary<int, BallData> ballDataRegistry = new Dictionary<int, BallData>();
    public Dictionary<int, int> ballWeights = new Dictionary<int, int>(); // weight of propability 
    private int baseBallWeight = 10;

    // Create the dictionnary of each ball with his effetc
    public void InitializeRegistry(int pStarBallAmount)
    {
        ballDataRegistry.Clear();
        ballWeights.Clear();
        for (int i = 0; i <= pStarBallAmount - 1; i++)
        {
            ballDataRegistry[i] = new BallData(i, new BasicBall(), basicBallTexture, EBallId.Basic);
            ballWeights[i] = baseBallWeight; // Initial weight of probability
        }
    }


    public void AssignSpecialBalls(int pBalleAmount, BallEffectRes pEffectCreator, Texture2D pTexture, EBallId pNewBallId)
    {
        // Recupere toutes les cles (numeros) des balles qui sont encore Basic
        var availableKeys = ballDataRegistry
            .Where(x => x.Value.ballId == EBallId.Basic)
            .Select(x => x.Key)
            .ToList();

        for (int i = 0; i < pBalleAmount; i++)
        {
            
            if (availableKeys.Count == 0)
            {
                break;
            }

            // Pioche un index au hasard dans la liste
            int randomIndex = GD.RandRange(0, availableKeys.Count - 1);
            int targetBallNumber = availableKeys[randomIndex];

            // On retire la cle de la liste pour ne pas la repiocher au tour suivant
            availableKeys.RemoveAt(randomIndex);

            ReplaceBallEffect(targetBallNumber, pEffectCreator, pTexture, pNewBallId);
        }
    }

    public void ReplaceBallEffect(int pTargetBallNumber, BallEffectRes pNewEffect, Texture2D pBallTexture, EBallId pNewBallId)
    {
        if (ballDataRegistry.ContainsKey(pTargetBallNumber))
        {
            ballDataRegistry[pTargetBallNumber] = new BallData(pTargetBallNumber, pNewEffect, pBallTexture, pNewBallId);
        }
        else
        {
            GD.PrintErr($"Impossible, la balle {pTargetBallNumber} n existe pas encore.");
        }
    }


    // Add 10 ball to the dictionnary of balls
    public void ExpandRegistry(int pAmountBallAdded)
    {
        for (int i = 0; i < pAmountBallAdded; i++)
        {
            int newIndex = ballDataRegistry.Count;
            ballDataRegistry.Add(newIndex, new BallData(newIndex, new BasicBall(), basicBallTexture, EBallId.Basic));
            ballWeights.Add(newIndex, baseBallWeight);
        }
    }


}
