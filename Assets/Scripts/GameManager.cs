using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Player Stats")]
    public int playerLives = 3;
    public int pumpkinsCollected = 0;

    [Header("UI Elements")]
    public TextMeshProUGUI livesText;
    public TextMeshProUGUI pumpkinsText;
    public GameObject gameOverText;     // Assign a TextMeshProUGUI object (Game Over message)
    public GameObject restartButton;    // Assign a Button object (Restart button)

    private void Awake()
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
        UpdateUI();

        // Hide Game Over UI at start
        if (gameOverText != null) gameOverText.SetActive(false);
        if (restartButton != null) restartButton.SetActive(false);
    }

    public void PlayerTookHit()
    {
        playerLives--;
        UpdateUI();

        if (playerLives <= 0)
        {
            GameOver();
        }
    }

    public void PumpkinCollected()
    {
        pumpkinsCollected++;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (livesText != null)
            livesText.text = "Lives: " + playerLives;

        if (pumpkinsText != null)
            pumpkinsText.text = "Pumpkins: " + pumpkinsCollected;
    }

    void GameOver()
    {
        // Show Game Over UI
        if (gameOverText != null) gameOverText.SetActive(true);
        if (restartButton != null) restartButton.SetActive(true);

        // Optional: Freeze gameplay
        // Time.timeScale = 0f;
    }

    // ✅ IMPORTANT: PUBLIC + VOID + NO PARAMETERS
    public void RestartGame()
    {
        // Time.timeScale = 1f; // If you froze time
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
