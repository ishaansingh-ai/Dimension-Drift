using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text bestScoreText;

    private bool isGameOver;
    private float score;
    private int coins;

    [SerializeField] private TMP_Text coinText;
    [SerializeField] private TMP_Text coinsCollectedText;
    

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }

    private void Start()
    {
        gameOverPanel.SetActive(false);
    }

    private void Update()
    {
        if (isGameOver)
            return;

        score += Time.deltaTime * 10f;

        scoreText.text =
            "Score: " + Mathf.FloorToInt(score);
        
        coinText.text =
            "Coins: " + coins;
    }

    public void GameOver()
    {
        if (isGameOver)
            return;

        isGameOver = true;

        PlayerController player =
            FindFirstObjectByType<PlayerController>();

        if (player != null)
            player.CanMove = false;

        int finalScore =
            Mathf.FloorToInt(score);

        int bestScore =
            PlayerPrefs.GetInt("BestScore", 0);

        if (finalScore > bestScore)
        {
            bestScore = finalScore;

            PlayerPrefs.SetInt(
                "BestScore",
                bestScore
            );

            PlayerPrefs.Save();
        }

        finalScoreText.text =
            "Final Score: " + finalScore;

        bestScoreText.text =
            "Best Score: " + bestScore;
        
        coinsCollectedText.text =
            "Coins Collected: " + coins;

        gameOverPanel.SetActive(true);
    }
    public int GetScore()
    {
        return Mathf.FloorToInt(score);
    }
    
    public void AddCoin()
    {
        coins++;
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}