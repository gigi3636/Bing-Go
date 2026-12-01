using Godot;
using System;
using System.Collections.Generic;

public partial class MarketInventory : Node
{
    [Export] private PlayerDataRes playerData;
    [Export] private BallRes[] ballRes; 
    
    // Offers object, containe the ball res and the amount
    public record MarketOffer(BallRes pBallRes, int pBallQuantity);

    // ref of the 3 offers
    public List<MarketOffer> currentOffers { get; private set; } = new();

    private RandomNumberGenerator rand = new RandomNumberGenerator();

    public List<MarketOffer> InitMarket(int count = 3)
    {
        currentOffers.Clear();

        // Construire le pool des balles eligibles (debloque et plus que 0)
        
        var lPool = new List<(BallRes ballType, int weight, int quantity)>(); // Liste d'objets contenant 3 info sur la balle

        foreach (BallRes ball in ballRes)
        {
            if (!TryGetBallStats(ball, out int weight, out int quantity))
                continue;

            if (weight > 0) lPool.Add((ball, weight, quantity));


        }

        // Tirage pondere sans remise , 3 differente
        int picks = Math.Min(count, lPool.Count);

        for (int i = 0; i < picks; i++)
        {
            int totalWeight = 0;
            foreach (var entry in lPool)
                totalWeight += entry.weight;

            int roll = rand.RandiRange(1, totalWeight);
            int cumulative = 0;

            for (int j = 0; j < lPool.Count; j++)
            {
                cumulative += lPool[j].weight;
                if (roll <= cumulative)
                {
                    currentOffers.Add(new MarketOffer(lPool[j].ballType, lPool[j].quantity));
                    lPool.RemoveAt(j); // retire pour pas avoir de doublons
                    break;
                }
            }
        }

        return currentOffers;
    }

    private bool TryGetBallStats(BallRes ball, out int weight, out int quantity)
    {
        weight = 0;
        quantity = 0;

        bool unlocked = ball.isUnlocked;
        int level = ball.ballLevel;

        if (playerData?.playerDataSave?.ballInventory != null &&
            playerData.playerDataSave.ballInventory.TryGetValue(ball.ballName, out BallDataSave save))
        {
            unlocked = save.isUnlocked;
            level = save.ballLevel;
        }

        if (!unlocked || ball.dropPercents == null || ball.dropPercents.Length == 0)
            return false;

        int percentIdx = Math.Clamp(level, 0, ball.dropPercents.Length - 1);
        weight = ball.dropPercents[percentIdx];

        if (ball.ballNumbers != null && ball.ballNumbers.Length > 0)
        {
            int numIdx = Math.Clamp(level, 0, ball.ballNumbers.Length - 1);
            quantity = ball.ballNumbers[numIdx];
        }

        return true;
    }
}