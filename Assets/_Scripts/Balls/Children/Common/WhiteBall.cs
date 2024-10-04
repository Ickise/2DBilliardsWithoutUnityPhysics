using UnityEngine;

public class WhiteBall : Ball
{
    protected override void Start()
    {
        base.Start();
    }

    public void HitBall(Vector2 addedForce)
    {
        velocity += addedForce;
    }
}