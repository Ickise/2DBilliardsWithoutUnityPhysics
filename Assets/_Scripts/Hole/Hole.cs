using UnityEngine;

public class Hole : MonoBehaviour
{
    [SerializeField] private float radius = 0.55f;

    private Ball whiteBallComponent;

    private Transform holeTransform;
    [SerializeField] private Transform whiteBallTransform;

    private Vector3 originalWhiteBallPosition;

    private void Start()
    {
        Initialize();
    }

    void Initialize()
    {
        holeTransform = GetComponent<Transform>();
        HoleManager.instance.AddHole(this);

        originalWhiteBallPosition = whiteBallTransform.position;
        whiteBallComponent = whiteBallTransform.GetComponent<Ball>();
    }

    private void Update()
    {
        CheckBalls();
    }

    private void CheckBalls()
    {
        for (int i = 0; i < BallManager.instance.balls.Count; i++)
        {
            Ball otherBall = BallManager.instance.balls[i];

            if (otherBall)
            {
                CheckCollisions(otherBall);
            }
        }
    }

    private void CheckCollisions(Ball ball)
    {
        //ici je vais check toutes les boules qui entre dans un trou, si elle est rouge ou jaune je fais quelque chose, si elle est blanche elle fait autre chose et pareil pour la boule noire
        //j'utilise le même principe que dans le script Ball
        float distance = Vector2.Distance(holeTransform.position, ball.transform.position);
        float radiusSum = radius + ball.radius;

        if (distance < radiusSum)
        {
            ball.gameObject.SetActive(false);

            if (ball.GetType() == typeof(BlackBall))
            {
                GameManager.instance.CheckVictory();
            }

            if (ball.GetType() == typeof(WhiteBall))
            {
                ResetWhiteBall();
                return;
            }

            UpdateManagers(ball);
        }
    }

    private void UpdateManagers(Ball ball)
    {
        HoleManager.instance.AddScore(ball);
        ScoreManager.instance.UpdateScoreText(ball);
        BallManager.instance.RemoveBall(ball);
    }

    private void ResetWhiteBall()
    {
        whiteBallTransform.position = originalWhiteBallPosition;
        whiteBallComponent.velocity = Vector2.zero;
        whiteBallComponent.gameObject.SetActive(true);
    }
}