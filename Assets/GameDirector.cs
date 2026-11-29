using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameDirector : MonoBehaviour
{
    public static GameDirector Instance { get; private set; }

    [SerializeField] private float gameDuration = 30f;
    [SerializeField] private int appleScore = 10;
    [SerializeField] private int bombPenalty = 10;
    [SerializeField] private Text scoreText;
    [SerializeField] private Text timerText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text gameOverText;
    [SerializeField] private GameObject difficultyPanel;
    [SerializeField] private ItemFactory factory;
    [SerializeField] private BasketController basket;

    private int score;
    private float remainingTime;
    private bool isGameOver;
    private bool isPlaying;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        score = 0;
        remainingTime = gameDuration;
        isGameOver = true;
        isPlaying = false;

        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (difficultyPanel != null) difficultyPanel.SetActive(true);
        if (factory != null) factory.StopSpawning();
        if (basket != null) basket.SetCanMove(false);

        UpdateUI();
    }

    private void Update()
    {
        if (!isPlaying || isGameOver) return;

        remainingTime -= Time.deltaTime;
        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            EndGame();
        }

        UpdateUI();
    }

    public void StartEasy() => StartGame(GameDifficulty.Easy);
    public void StartHard() => StartGame(GameDifficulty.Hard);

    private void StartGame(GameDifficulty difficulty)
    {
        score = 0;
        remainingTime = gameDuration;
        isGameOver = false;
        isPlaying = true;

        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (difficultyPanel != null) difficultyPanel.SetActive(false);

        if (factory != null)
        {
            factory.SetDifficulty(difficulty);
            factory.StartSpawning();
        }

        if (basket != null)
        {
            basket.SetCanMove(true);
        }

        UpdateUI();
    }

    public void CollectApple()
    {
        if (!isPlaying || isGameOver) return;
        score += appleScore;
        UpdateUI();
    }

    public void HitBomb()
    {
        if (!isPlaying || isGameOver) return;
        score -= bombPenalty;
        UpdateUI();
    }

    private void EndGame()
    {
        isGameOver = true;
        isPlaying = false;
        UpdateUI();

        if (factory != null) factory.StopSpawning();
        if (basket != null) basket.SetCanMove(false);
        if (gameOverText != null) gameOverText.text = $"Game Over\nScore: {score}";
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
    }

    private void UpdateUI()
    {
        if (scoreText != null) scoreText.text = $"Score: {score}";
        if (timerText != null) timerText.text = $"Time: {Mathf.CeilToInt(remainingTime)}";
    }
}