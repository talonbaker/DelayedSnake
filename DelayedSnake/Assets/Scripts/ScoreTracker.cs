using System;
using UnityEngine;

[DisallowMultipleComponent]
public class ScoreTracker : MonoBehaviour
{
    public static ScoreTracker Instance { get; private set; }

    public int Score { get; private set; }
    public event Action<int> OnScoreChanged;

    SnakeHead snake;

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
    }

    void OnDestroy()
    {
        if (snake != null) snake.OnGrew -= HandleGrew;
        if (Instance == this) Instance = null;
    }

    void HandleGrew()
    {
        Score++;
        OnScoreChanged?.Invoke(Score);
    }
}
