using UnityEngine;
using TMPro;
using System;

public class TimerController : MonoBehaviour
{
    [SerializeField] GameManager gameManager;
    [SerializeField] TextMeshProUGUI timer;
    [SerializeField] LevelController levelController;
    [SerializeField] BombController bombController;
    private float timeLimitInSeconds;
    private float timeRemaining;
    private bool isTimerRunning = false;
    public bool IsTimerRunning { get; set; }

    public event Action OnTimerFinished;

    private void OnEnable()
    {   levelController.OnLevelDataLoaded += HandleLevelDataLoaded;
        gameManager.OnStartGame += HandleStartGame;
        bombController.OnMistakeMade += HandleMistakeMade;
        bombController.OnDefuseBomb += HandleDefuseBomb;
        bombController.OnExplossion += HandleExplossion;
        gameManager.OnGameOver += HandleGameOver;
        gameManager.OnCleanLevel += HandleGameOver;
    }
    private void OnDisable()
    {
        levelController.OnLevelDataLoaded -= HandleLevelDataLoaded;
        gameManager.OnStartGame -= HandleStartGame;
        bombController.OnMistakeMade -= HandleMistakeMade;
        bombController.OnDefuseBomb -= HandleDefuseBomb;
        //bombController.OnExplossion -= HandleExplossion;
        gameManager.OnGameOver -= HandleGameOver;
        gameManager.OnCleanLevel -= HandleGameOver;
    }

    private void Awake()
    {
        if (gameManager == null)
            gameManager = FindFirstObjectByType<GameManager>();

        if (levelController == null)
            levelController = FindFirstObjectByType<LevelController>();

        if (bombController == null)
            bombController = GetComponentInParent<BombController>();

        timer.text = "00:00";
        IsTimerRunning = false;
    }

    private void Update()
    {
        if(timeRemaining > 0f && IsTimerRunning)
        {
            timeRemaining -= Time.deltaTime;
            if (timeRemaining < 0f)
            {
                timeRemaining = 0f;
                OnTimerFinished?.Invoke();
            }
            int minutes = Mathf.FloorToInt(timeRemaining / 60f);
            int seconds = Mathf.FloorToInt(timeRemaining % 60f);
            timer.text = $"{minutes:00}:{seconds:00}";
        }
    }

    private void HandleLevelDataLoaded(LevelData levelData)
    {
        timeLimitInSeconds = levelData.timeLimitInSeconds;
    }

    private void HandleStartGame()
    {
        timeRemaining = timeLimitInSeconds + Time.deltaTime; 
        IsTimerRunning = true;
    }

    private void HandleMistakeMade()
    {
        timeRemaining -= 10f;
        if (timeRemaining < 0f)
        {
            timeRemaining = 0f;
            OnTimerFinished?.Invoke();
        }
    }

    private void HandleDefuseBomb()
    {
        //isTimerRunning = false;
    }

    private void HandleExplossion()
    {
        //isTimerRunning = false;
        timer.text = "";
    }

    private void HandleGameOver()
    {
        bombController.OnExplossion -= HandleExplossion;
        timer.text = "";
    }
}
