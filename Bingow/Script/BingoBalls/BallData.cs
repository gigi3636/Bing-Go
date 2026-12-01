using Godot;
using System;

public class BallData
{
    public int ballNumber { get; private set; }
    public BallEffectRes ballEffect { get; private set; }

    public Texture2D texture { get; private set; }

    public EBallId ballId { get; private set; }

    public BallData(int number, BallEffectRes initialEffect, Texture2D pTextureRect , EBallId pBallId)
    {
        ballNumber = number;
        ballEffect = initialEffect;
        texture = pTextureRect;
        ballId = pBallId;

    }

}

public enum EBallId
{
    Basic = 0,
    CrossBall = 1,
    GoldenBall = 2,
    MultiplierBall = 3,
    RandomBall = 4,
    SquarreBall = 5,
    RedoBall = 6,
}
