using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class BagContaining 
{
    public List<BallEffectRes> bagBalls {  get; private set; }
    RandomNumberGenerator rand = new RandomNumberGenerator();

    public BagContaining (int pBallAmount, Func<BallEffectRes> createBallFunc, int pPlayerNumberBalls)
    {
        bagBalls = new List<BallEffectRes> ();

        while (bagBalls.Count <= pBallAmount)
        {

            int lBallNumber = rand.RandiRange(0, pBallAmount - 1);
            BallEffectRes lNewBall = createBallFunc();


            if ( !bagBalls.Contains(lNewBall)) bagBalls.Add(lNewBall);

        }
    }

}
