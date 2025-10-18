using UnityEngine;
using TMPro; // For TextMeshPro UI
using UnityEngine.SceneManagement; // For scene reload
using System.Collections;



public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Player Settings")]
    public PlayerController player;
    public int playerLives = 3;

    [Header("Pumpkins")]
    public PumpkinSpawnManager pumpkinSpawner; // Reference your spawn manager
    private int totalPumpkins;
    private int collectedPumpkins = 0;

    [Header("UI")]
    public GameObject gameOverPanel;
    public GameObject levelCompletePanel;
    public TMP_Text livesText;    // TextMeshPro text for lives
    public TMP_Text pumpkinText;  // TextMeshPro text for pumpkin count

    private bool gameStarted = false;

    [Header("Menu")]
    public MenuController menuController; // Direct reference to avoid FindObjectOfType

    [HideInInspector]
    public static bool skipStartMenu = false;






    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        // Get total pumpkins from the spawner
        if (pumpkinSpawner != null)
            totalPumpkins = pumpkinSpawner.pumpkinCount;

        UpdateLivesUI();
        UpdatePumpkinUI();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);

        // Disable player movement until game starts
        if (player != null)
            player.enabled = false;

        // Skip start panels if restarting
        if (skipStartMenu)
        {
            skipStartMenu = false; // reset flag

            if (player != null)
                player.enabled = true;

            collectedPumpkins = 0;
            playerLives = 3;
            UpdateLivesUI();
            UpdatePumpkinUI();

            // Hide panels using direct reference
            if (menuController != null)
                menuController.HidePanels();
        }
        
    }


    // Called from Start button in UI
    public void StartGame()
    {
        gameStarted = true;
        collectedPumpkins = 0;
        UpdatePumpkinUI();

        playerLives = 3;
        UpdateLivesUI();

        if (player != null)
            player.enabled = true; // Enable player movement
    }

    // Called from PlayerController when hit by ghost
    public void PlayerTookHit()
    {
        playerLives--;
        UpdateLivesUI();

        if (playerLives <= 0)
        {
            GameOver();
        }
    }

    // Called from DetectCollisions when player collects a pumpkin
    public void PumpkinCollected()
    {
        collectedPumpkins++;
        UpdatePumpkinUI();

        if (collectedPumpkins >= totalPumpkins)
        {
            LevelComplete();
        }
    }

    void UpdateLivesUI()
    {
        if (livesText != null)
            livesText.text = $"Lives: {playerLives}";
    }

    void UpdatePumpkinUI()
    {
        if (pumpkinText != null)
            pumpkinText.text = $"Pumpkins: {collectedPumpkins}/{totalPumpkins}";
    }

    void GameOver()
    {
        if (player != null)
            player.enabled = false;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Debug.Log("Game Over! You lost all lives.");
    }



    void LevelComplete()
    {
        if (player != null)
            player.enabled = false;

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(true);

        Debug.Log("Congratulations! All pumpkins collected.");
    }

    // Restart the current level
    public void RestartGame()
{
    skipStartMenu = true; // <-- Set flag before reloading
    Scene currentScene = SceneManager.GetActiveScene();
    SceneManager.LoadScene(currentScene.name);
}
    
    

}
