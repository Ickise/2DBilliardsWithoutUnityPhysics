using System.Linq;
using UnityEngine;

public class Ball : MonoBehaviour
{
    [HideInInspector] public Vector2 velocity;

    public float radius = 0.25f;

    private Transform ballTransform;

    private float friction = 0.99f;

    private float gravity = 9.81f;

    private float drag = -0.1f;

    protected virtual void Start()
    {
        Initialize();
    }

    private void Initialize()
    {
        velocity = Vector2.zero;
        ballTransform = GetComponent<Transform>();
        BallManager.instance.AddBall(this);
    }

    protected void Update()
    {
        ApplyVelocityWithFrictionOnBall();
        CheckWallCollisions();
        CheckOtherBalls();
    }

    private void ApplyVelocityWithFrictionOnBall()
    {
        Vector2 dragForce = drag * gravity * velocity;
        
        ballTransform.position += (Vector3)(velocity * Time.deltaTime);

        velocity += dragForce * Time.deltaTime;
    }

    private void CheckOtherBalls()
    {
        //j'utilise une liste de boule que j'initialise au début en ajoutant chaque boule à la liste, cela me facilite le travail
        foreach (Ball otherBall in BallManager.instance.balls.Where(otherBall => otherBall != this))
        {
            CheckCollisions(otherBall);
        }
    }

    private void CheckWallCollisions()
    {
        //ici je check si ma boule entre en collision avec un mur tout simplement en comparant la position et je lui réinjecte une vélocité
        Vector2 currentPosition = ballTransform.position;

        if (currentPosition.x - radius < GameManager.instance.xMinWallSize)
        {
            velocity.x = Mathf.Abs(velocity.x);
        }
        else if (currentPosition.x + radius > GameManager.instance.xMaxWallSize)
        {
            velocity.x = -Mathf.Abs(velocity.x);
        }

        if (currentPosition.y - radius < GameManager.instance.yMinWallSize)
        {
            velocity.y = Mathf.Abs(velocity.y);
        }
        else if (currentPosition.y + radius > GameManager.instance.yMaxWallSize)
        {
            velocity.y = -Mathf.Abs(velocity.y);
        }
    }

    private void CheckCollisions(Ball otherBall)
    {
        //ici je vais check en en permanence les collisions via un calcul de distance et une comparaison de radius
        float distance = Vector2.Distance(ballTransform.position, otherBall.ballTransform.position);
        float radiusSum = radius + otherBall.radius;

        if (distance < radiusSum)
        {
            ChangeVelocityOnCollision(otherBall);
        }
    }

    private void ChangeVelocityOnCollision(Ball otherBall)
    {
        Vector2 normalizedDistance = (otherBall.ballTransform.position - ballTransform.position).normalized;
        Vector2 relativeVelocity = otherBall.velocity - velocity; //vitesse relative de A2 par rapport à A1
        var dotProduct = Vector2.Dot(relativeVelocity, normalizedDistance); //produit scalaire pour obtenir un float

        if (dotProduct > 0)
        {
            return;
        }

        float
            restitution =
                0.9f; // Random.Range(0.90f, 0.96f); //Valeur approximative du coefficient de restitution d'une boule de billiard trouvée sur internet
        float impulse = -(1 + restitution) * dotProduct / 2; //l'impulsion

        velocity -= impulse * normalizedDistance; //j'implémente la nouvelle vélocité de ma boule et à l'autre boule
        otherBall.velocity += impulse * normalizedDistance;
    }
}