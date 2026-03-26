using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    
    [Header("UI Settings")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private GameObject restartButton;

    [Header("Game Values")]
    [SerializeField] private float timeRemaining = 60f;
    
    private int _currentScore = 0;
    private bool _isGameActive = true;
    
    public bool IsGameActive => _isGameActive;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        UpdateScoreUI();
        Time.timeScale = 1; // Ensure time is moving at start
        restartButton.SetActive(false);
    }

    void Update()
    {
        if (_isGameActive)
        {
            HandleTimer();
        }
    }

    private void HandleTimer()
    {
        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;

            // Calculate minutes and seconds
            int minutes = Mathf.FloorToInt(timeRemaining / 60);
            int seconds = Mathf.FloorToInt(timeRemaining % 60);

            // Format as mm:ss using string interpolation
            // D2 ensures there are always at least two digits (e.g., 05 instead of 5)
            timerText.text = string.Format("Time: {0:D2}:{1:D2}", minutes, seconds);
        }
        else
        {
            timeRemaining = 0;
            timerText.text = "Time: 00:00"; // Ensure it stays at zero
            _isGameActive = false;
            OnTimerEnd();
        }
    }

    public void AddScore(int amount)
    {
        if (!_isGameActive) return;

        _currentScore += amount;
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        scoreText.text = "Score: " + _currentScore;
    }

    public void RestartGame()
    {
        _isGameActive = false;
        
        // Show the restart button and pause the physics/game loop
        restartButton.SetActive(true);
        Time.timeScale = 0;

        // Free the mouse for menu interaction
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void OnTimerEnd()
    {
        timerText.text = "TIME UP!";
        RestartGame(); 
    }

    public void OnRestartButtonPressed()
    {
        Time.timeScale = 1; // Reset time before loading or the scene will be frozen
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}