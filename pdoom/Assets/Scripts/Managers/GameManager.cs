using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game State")]
    private GameState currentState = GameState.Playing;
    private int score = 0;
    private float gameTime = 0f;
    private int collectiblesCollected = 0;

    public enum GameState
    {
        Menu,
        Playing,
        Paused,
        GameOver,
        Victory
    }

    // Events
    public delegate void ScoreChangedDelegate(int newScore);
    public event ScoreChangedDelegate OnScoreChanged;

    public delegate void GameStateChangedDelegate(GameState newState);
    public event GameStateChangedDelegate OnGameStateChanged;

    private void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Initialize score display
        OnScoreChanged?.Invoke(score);
    }

    private void Update()
    {
        if (currentState == GameState.Playing)
        {
            gameTime += Time.deltaTime;
        }

        // Pause functionality
        if (Input.GetKeyDown(KeyCode.Escape) && currentState == GameState.Playing)
        {
            PauseGame();
        }
        else if (Input.GetKeyDown(KeyCode.Escape) && currentState == GameState.Paused)
        {
            ResumeGame();
        }
    }

    public void AddScore(int points)
    {
        score += points;
        OnScoreChanged?.Invoke(score);
    }

    public void CollectItem()
    {
        collectiblesCollected++;
        AddScore(5);
    }

    public void PlayerDied()
    {
        // Can trigger game over or just respawn
        // For now, we'll just respawn via PlayerHealth
    }

    public void BossDefeated()
    {
        SetGameState(GameState.Victory);
    }

    public void GameOver()
    {
        SetGameState(GameState.GameOver);
    }

    public void PauseGame()
    {
        SetGameState(GameState.Paused);
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        SetGameState(GameState.Playing);
        Time.timeScale = 1f;
    }

    public void LoadScene(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        score = 0;
        gameTime = 0f;
        collectiblesCollected = 0;
        OnScoreChanged?.Invoke(score); // Notify UI of score reset
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        SetGameState(GameState.Playing);
    }

    public void QuitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }

    private void SetGameState(GameState newState)
    {
        currentState = newState;
        OnGameStateChanged?.Invoke(newState);
    }

    // Getters
    public int GetScore() => score;
    public float GetGameTime() => gameTime;
    public int GetCollectiblesCollected() => collectiblesCollected;
    public GameState GetGameState() => currentState;
}
