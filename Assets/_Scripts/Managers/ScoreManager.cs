using TMPro;
using UnityEngine;

public class ScoreManager : GenericSingletonClass<ScoreManager>
{
    public static ScoreManager instance;

    [SerializeField] private TextMeshProUGUI redScore;
    [SerializeField] private TextMeshProUGUI yellowScore;
    [SerializeField] private TextMeshProUGUI powerText;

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
    }

    private void Start()
    {
        Initialize();
    }

    private void Initialize()
    {
        redScore.text = "Red Score: 0";
        yellowScore.text = "Yellow Score: 0";
    }

    public void UpdateScoreText(Ball ball)
    {
        TextMeshProUGUI textToUpdate = ball.GetType() == typeof(RedBall) ? redScore : yellowScore;

        textToUpdate.text = ball.GetType() == typeof(RedBall)
            ? "Red Score: " + HoleManager.instance.redBalls.Count
            : "Yellow Score: " + HoleManager
                .instance.yellowBalls.Count;
    }

    public void UpdatePowerText(float currentPower)
    {
        powerText.text = "Power: " + Mathf.Round(currentPower);
    }
}