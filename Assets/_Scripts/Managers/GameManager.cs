using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public float xMinWallSize = -10f;
    public float xMaxWallSize = 10f;
    public float yMinWallSize = -5f;
    public float yMaxWallSize = 5f;

    [SerializeField] private GameObject lastScreen;
    [SerializeField] private GameObject inGameScreen;

    [SerializeField] private TextMeshProUGUI resultText;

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

        lastScreen.SetActive(false);
    }

    public void CheckVictory()
    {
        if (PlayerManager.instance.currentIndexPlayer == 0 && HoleManager.instance.redBalls.Count == 7)
        {
            WinGame(0);
        }
        else if (PlayerManager.instance.currentIndexPlayer == 0)
        {
            LooseGame(1);
        }

        if (PlayerManager.instance.currentIndexPlayer == 1 && HoleManager.instance.yellowBalls.Count == 7)
        {
            WinGame(1);
        }
        else if (PlayerManager.instance.currentIndexPlayer == 1)
        {
            LooseGame(0);
        }
    }

    private void LooseGame(int currentIndexPlayer)
    {
        EnableSreen();
        UpdateResultText(currentIndexPlayer);
    }

    private void WinGame(int currentIndexPlayer)
    {
        EnableSreen();
        UpdateResultText(currentIndexPlayer);
    }

    private void EnableSreen()
    {
        lastScreen.SetActive(true);
        inGameScreen.SetActive(false);
    }

    private void UpdateResultText(int currentIndexPlayer)
    {
        resultText.text = currentIndexPlayer == 0 ? "RedPlayerWin" : "YellowPlayerWin";
    }
}