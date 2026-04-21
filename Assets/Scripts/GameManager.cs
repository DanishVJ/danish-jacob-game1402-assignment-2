using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameManager : Singleton<GameManager>
{
    [Header("UI Settings")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private GameObject restartButton;
    [SerializeField] private GameObject resumeButton;
    [SerializeField] private GameObject pausePanel;

    [Header("Input Settings")]
    [SerializeField] private InputAction pauseAction;

    [Header("Game Values")]
    [SerializeField] private float timeRemaining = 60f;
    
    private int _currentScore = 0;
    private bool _isGameActive = true;
    
    public bool IsGameActive => _isGameActive;
    
    void Start()
    {
        UpdateScoreUI();
        Time.timeScale = 1; // Ensure time is moving at start
        restartButton.SetActive(false);
        
        // Ensure menu is closed at start
        if(pausePanel != null) pausePanel.SetActive(false);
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

    private void OnEnable()
    {
        GameEvents.OnPlayerDeath += RestartGame;
        pauseAction.Enable();
        pauseAction.performed += OnPausePerformed;
    }

    private void OnDisable()
    {
        GameEvents.OnPlayerDeath -= RestartGame;
        pauseAction.performed -= OnPausePerformed;
        pauseAction.Disable();
    }

    private void OnPausePerformed(InputAction.CallbackContext context)
    {
        TogglePause();
    }

    // Handles button logic
    private void UpdateMenuButtons()
    {
        // If game is active, show resume. If dead, show restart.
        if (resumeButton != null) resumeButton.SetActive(_isGameActive);
        if (restartButton != null) restartButton.SetActive(!_isGameActive);
    }

    public void TogglePause()
    {
        if (pausePanel == null) return;

        bool isPaused = !pausePanel.activeSelf;
    
        // If we are opening the menu, refresh the buttons first
        if (isPaused)
        {
            UpdateMenuButtons(); 
        }

        pausePanel.SetActive(isPaused);
        Time.timeScale = isPaused ? 0 : 1;
        Cursor.lockState = isPaused ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isPaused;
    }

    public void RestartGame()
    {
        _isGameActive = false; // Player is dead
        Time.timeScale = 0;    // Freeze game
    
        UpdateMenuButtons();   // Refresh buttons to show Restart
        pausePanel.SetActive(true); // Force menu open
    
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