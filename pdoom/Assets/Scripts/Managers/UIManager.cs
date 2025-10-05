using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("HUD Elements")]
    [SerializeField] private Image[] healthHearts;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private Image dashCooldownFill;

    [Header("Screen Panels")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject victoryPanel;

    [Header("Game Over Screen")]
    [SerializeField] private TextMeshProUGUI gameOverScoreText;

    [Header("Victory Screen")]
    [SerializeField] private TextMeshProUGUI victoryScoreText;
    [SerializeField] private TextMeshProUGUI victoryTimeText;
    [SerializeField] private TextMeshProUGUI victoryCollectiblesText;

    private PlayerHealth playerHealth;
    private PlayerController playerController;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Find player components
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerHealth = player.GetComponent<PlayerHealth>();
            playerController = player.GetComponent<PlayerController>();

            // Subscribe to health events
            if (playerHealth != null)
            {
                playerHealth.OnHealthChanged += UpdateHealthDisplay;
                // Initialize health display immediately
                UpdateHealthDisplay(playerHealth.GetCurrentHealth(), playerHealth.GetMaxHealth());
            }
        }

        // Subscribe to game manager events
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnScoreChanged += UpdateScore;
            GameManager.Instance.OnGameStateChanged += OnGameStateChanged;
        }

        // Hide all panels initially
        HideAllPanels();
        
        // Initialize HUD with current score
        if (GameManager.Instance != null)
        {
            UpdateScore(GameManager.Instance.GetScore());
        }
        else
        {
            UpdateScore(0);
        }
    }

    private void Update()
    {
        UpdateDashCooldown();
    }

    private void UpdateHealthDisplay(int currentHealth, int maxHealth)
    {
        for (int i = 0; i < healthHearts.Length; i++)
        {
            healthHearts[i].enabled = i < currentHealth;
        }
    }

    private void UpdateScore(int newScore)
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + newScore.ToString();
        }
    }

    private void UpdateDashCooldown()
    {
        if (dashCooldownFill != null && playerController != null)
        {
            dashCooldownFill.fillAmount = playerController.GetDashCooldownPercent();
        }
    }

    private void OnGameStateChanged(GameManager.GameState newState)
    {
        HideAllPanels();

        switch (newState)
        {
            case GameManager.GameState.Paused:
                ShowPausePanel();
                break;
            case GameManager.GameState.GameOver:
                ShowGameOverPanel();
                break;
            case GameManager.GameState.Victory:
                ShowVictoryPanel();
                break;
        }
    }

    private void HideAllPanels()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (victoryPanel != null) victoryPanel.SetActive(false);
    }

    private void ShowPausePanel()
    {
        if (pausePanel != null)
        {
            pausePanel.SetActive(true);
        }
    }

    private void ShowGameOverPanel()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            
            if (gameOverScoreText != null && GameManager.Instance != null)
            {
                gameOverScoreText.text = "Score: " + GameManager.Instance.GetScore();
            }
        }
    }

    private void ShowVictoryPanel()
    {
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);

            if (GameManager.Instance != null)
            {
                if (victoryScoreText != null)
                {
                    victoryScoreText.text = "Score: " + GameManager.Instance.GetScore();
                }

                if (victoryTimeText != null)
                {
                    float time = GameManager.Instance.GetGameTime();
                    int minutes = Mathf.FloorToInt(time / 60);
                    int seconds = Mathf.FloorToInt(time % 60);
                    victoryTimeText.text = string.Format("Time: {0:00}:{1:00}", minutes, seconds);
                }

                if (victoryCollectiblesText != null)
                {
                    victoryCollectiblesText.text = "Collectibles: " + GameManager.Instance.GetCollectiblesCollected();
                }
            }
        }
    }

    // Button callbacks
    public void OnResumeButton()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResumeGame();
        }
    }

    public void OnRestartButton()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RestartLevel();
        }
    }

    public void OnMainMenuButton()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.LoadScene("MainMenu");
        }
    }

    private void OnDestroy()
    {
        // Unsubscribe from events
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged -= UpdateHealthDisplay;
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnScoreChanged -= UpdateScore;
            GameManager.Instance.OnGameStateChanged -= OnGameStateChanged;
        }
    }
}
