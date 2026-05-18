using System;
using UnityEngine;

[DisallowMultipleComponent]
public class ScoreTracker : MonoBehaviour
{
    public static ScoreTracker Instance { get; private set; }

    public int Score { get; private set; }
    public event Action<int> OnScoreChanged;

    SnakeHead snake;
    GameController controller;

    public event System.Action<int, int> OnNewBestScore;

    public static ScoreTracker InstanceOrSpawn()
    {
        if (Instance != null) return Instance;
        var found = FindAnyObjectByType<ScoreTracker>();
        if (found != null) return found;
        var go = new GameObject("ScoreTracker (auto)");
        return go.AddComponent<ScoreTracker>();
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        snake = FindAnyObjectByType<SnakeHead>();
        if (snake != null) snake.OnGrew += HandleGrew;

        controller = GameController.InstanceOrSpawn();
        if (controller != null)
        {
            controller.OnGameOver += HandleRunEnded;
            controller.OnWon += HandleRunEnded;
        }
    }

    void OnDestroy()
    {
        if (snake != null) snake.OnGrew -= HandleGrew;
        if (controller != null)
        {
            controller.OnGameOver -= HandleRunEnded;
            controller.OnWon -= HandleRunEnded;
        }
        if (Instance == this) Instance = null;
    }

    void HandleRunEnded()
    {
        if (snake == null) return;
        if (HighScoreStore.TrySetBest(snake.controlDelay, Score))
        {
            OnNewBestScore?.Invoke(snake.controlDelay, Score);
        }
    }

    void HandleGrew()
    {
        Score++;
        OnScoreChanged?.Invoke(Score);
    }
}
