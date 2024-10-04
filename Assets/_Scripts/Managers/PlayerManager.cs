using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager instance;

    [SerializeField] private Cue cue;

    [SerializeField] private TextMeshProUGUI playerTurnText;

    private int[] players;
    public int currentIndexPlayer;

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

        players = new int[2];
    }

    private void Start()
    {
        Initialize();
    }

    private void Initialize()
    {
        currentIndexPlayer = Random.Range(0, 2);
        UpdatePlayerTurnText();
    }

    public void ChangeTurn()
    {
        currentIndexPlayer++;

        if (currentIndexPlayer == players.Length)
        {
            currentIndexPlayer = 0;
        }

        UpdatePlayerTurnText();
    }

    private void UpdatePlayerTurnText()
    {
        playerTurnText.text = currentIndexPlayer == 0 ? "RedPlayer's turn" : "YellowPlayer's turn";
    }
}