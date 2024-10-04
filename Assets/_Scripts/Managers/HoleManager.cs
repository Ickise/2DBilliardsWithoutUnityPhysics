using System;
using System.Collections.Generic;
using UnityEngine;

public class HoleManager : MonoBehaviour
{
    public static HoleManager instance;

    public List<Hole> holes;

    public List<Type> redBalls;
    public List<Type> yellowBalls;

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

        holes = new List<Hole>();

        yellowBalls = new List<Type>();
        redBalls = new List<Type>();
    }

    public void AddHole(Hole hole)
    {
        holes.Add(hole);
    }

    public void AddScore(Ball ball)
    {
        //ici je mets à jour le score à chaque fois que j'ajoute une boule à la liste, une boule s'ajoute au score lorsqu'elle entre dans n'importe quel trou
        if (ball.GetType() == typeof(YellowBall))
        {
            yellowBalls.Add(typeof(YellowBall));
        }
        else if (ball.GetType() == typeof(RedBall))
        {
            redBalls.Add(typeof(RedBall));
        }
    }
}