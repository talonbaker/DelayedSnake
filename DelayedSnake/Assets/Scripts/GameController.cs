using System;
using UnityEngine;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
public class GameController : MonoBehaviour
{
    public static GameController Instance { get; private set; }

    public enum State { TitleScreen, Playing, Paused, GameOver, Won }

    [Header("Playfield")]
    [Tooltip("Playfield size in cells (width x height). Should match the visible play area on the notebook background.")]
    public Vector2Int playfieldSizeInCells = new Vector2Int(21, 15);

    [Tooltip("World-space center of the playfield.")]
    public Vector2 playfieldCenter = Vector2.zero;

    [Tooltip("World units per cell. Must match SnakeHead.cellSize.")]
    public float cellSize = 1f;

    [Header("Restart")]
    [Tooltip("Key that reloads the scene when the snake is dead.")]
    public KeyCode restartKey = KeyCode.R;
    [Tooltip("Key that toggles pause while playing.")]
    public KeyCode pauseKey = KeyCode.Escape;

    [Header("Visual backdrop (optional)")]
    [Tooltip("If set, spawns a backdrop sprite centered on the playfield and scaled to cover it. Leave empty to draw no backdrop.")]
    public Sprite backdropSprite;
    [Tooltip("Sorting layer for the backdrop sprite.")]
    public string backdropSortingLayer = "Default";
    [Tooltip("Sorting order — should sit behind every other sprite in the scene.")]
    public int backdropSortingOrder = -100;
    [Tooltip("Tint applied to the backdrop. Use this to fade or recolor the paper.")]
    public Color backdropColor = Color.white;
    [Tooltip("Extra cells of padding around the playfield that the backdrop should cover.")]
    [Min(0f)] public float backdropPaddingCells = 1.5f;

    public State CurrentState { get; private set; } = State.TitleScreen;

    public event Action OnGameOver;
    public event Action OnGameRestarting;
    public event Action OnWon;
    public event Action<State> OnStateChanged;
    public event Action OnPlayStarted;

    public bool IsRunFinished => CurrentState == State.GameOver || CurrentState == State.Won;

    public static GameController InstanceOrSpawn()
    {
        if (Instance != null) return Instance;
        var found = FindAnyObjectByType<GameController>();
        if (found != null) return found;
        var go = new GameObject("GameController (auto)");
        return go.AddComponent<GameController>();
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
        SpawnBackdrop();
    }

    void SpawnBackdrop()
    {
        if (backdropSprite == null) return;

        var go = new GameObject("PlayfieldBackdrop");
        go.transform.SetParent(transform, false);
        go.transform.position = new Vector3(playfieldCenter.x, playfieldCenter.y, 1f);

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = backdropSprite;
        sr.color = backdropColor;
        sr.sortingLayerName = backdropSortingLayer;
        sr.sortingOrder = backdropSortingOrder;

        Vector2 spriteWorldSize = backdropSprite.bounds.size;
        if (spriteWorldSize.x <= 0f || spriteWorldSize.y <= 0f) return;

        float targetWidth = (playfieldSizeInCells.x + backdropPaddingCells * 2f) * cellSize;
        float targetHeight = (playfieldSizeInCells.y + backdropPaddingCells * 2f) * cellSize;
        go.transform.localScale = new Vector3(targetWidth / spriteWorldSize.x, targetHeight / spriteWorldSize.y, 1f);
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Update()
    {
        if (IsRunFinished && Input.GetKeyDown(restartKey))
        {
            RestartScene();
            return;
        }

        if (Input.GetKeyDown(pauseKey))
        {
            if (CurrentState == State.Playing) Pause();
            else if (CurrentState == State.Paused) Resume();
        }
    }

    public void Pause()
    {
        if (CurrentState != State.Playing) return;
        CurrentState = State.Paused;
        OnStateChanged?.Invoke(CurrentState);
    }

    public void Resume()
    {
        if (CurrentState != State.Paused) return;
        CurrentState = State.Playing;
        OnStateChanged?.Invoke(CurrentState);
    }

    public bool IsInBounds(Vector3 worldPos)
    {
        return IsInBounds(worldPos, playfieldCenter, playfieldSizeInCells, cellSize);
    }

    public static bool IsInBounds(Vector3 worldPos, Vector2 center, Vector2Int sizeInCells, float cellSize)
    {
        float halfW = sizeInCells.x * 0.5f * cellSize;
        float halfH = sizeInCells.y * 0.5f * cellSize;
        const float eps = 1e-4f;
        return worldPos.x >= center.x - halfW - eps
            && worldPos.x <= center.x + halfW + eps
            && worldPos.y >= center.y - halfH - eps
            && worldPos.y <= center.y + halfH + eps;
    }

    public void StartPlaying()
    {
        if (CurrentState == State.Playing) return;
        CurrentState = State.Playing;
        OnPlayStarted?.Invoke();
        OnStateChanged?.Invoke(CurrentState);
    }

    public void TriggerGameOver()
    {
        if (IsRunFinished) return;
        CurrentState = State.GameOver;
        OnGameOver?.Invoke();
        OnStateChanged?.Invoke(CurrentState);
    }

    public void TriggerWin()
    {
        if (IsRunFinished) return;
        CurrentState = State.Won;
        OnWon?.Invoke();
        OnStateChanged?.Invoke(CurrentState);
    }

    public int PlayfieldCellCount => playfieldSizeInCells.x * playfieldSizeInCells.y;

    public void RestartScene()
    {
        OnGameRestarting?.Invoke();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
