using System.Collections.Generic;
using UnityEngine;

public class BallManager : MonoBehaviour
{
    public static BallManager instance;
    
    public List<Ball> balls;

    private void Awake()
    {
        PreInitialize();
    }
    private void PreInitialize()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        
        balls = new List<Ball>();
    }

    public void AddBall(Ball ball)
    {
        balls.Add(ball);
    }

    public void RemoveBall(Ball ball)
    {
        balls.Remove(ball);
    }
}