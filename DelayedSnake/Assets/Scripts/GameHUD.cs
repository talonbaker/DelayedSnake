using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class GameHUD : MonoBehaviour
{
    [Header("Style")]
    [Tooltip("Pixel font size for score and delay labels.")]
    public int labelFontSize = 24;
    [Tooltip("Pixel font size for the game-over headline.")]
    public int gameOverFontSize = 64;
    public Color labelColor = Color.black;
    public Color gameOverColor = new Color(0.7f, 0f, 0f, 1f);
    public Color winColor = new Color(0.0f, 0.5f, 0.1f, 1f);

    SnakeHead snake;
    ScoreTracker scoreTracker;
    GameController controller;

    Text scoreLabel;
    Text delayLabel;
    GameObject gameOverGroup;
    GameObject pausedGroup;
    GameObject wonGroup;
    GameObject canvasRoot;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void EnsureExists()
    {
        if (FindAnyObjectByType<GameHUD>() != null) return;
        var go = new GameObject("GameHUD (auto)");
        go.AddComponent<GameHUD>();
    }

    void Start()
    {
        snake = FindAnyObjectByType<SnakeHead>();
        scoreTracker = ScoreTracker.InstanceOrSpawn();
        controller = GameController.InstanceOrSpawn();

        BuildHud();

        if (scoreTracker != null)
        {
            scoreTracker.OnScoreChanged += HandleScoreChanged;
            scoreTracker.OnNewBestScore += HandleNewBestScore;
        }
        if (controller != null)
        {
            controller.OnGameOver += HandleGameOver;
            controller.OnWon += HandleWon;
            controller.OnGameRestarting += HandleGameRestarting;
            controller.OnStateChanged += HandleStateChanged;
        }

        SyncVisibility();
        RefreshLabels();
    }

    void OnDestroy()
    {
        if (scoreTracker != null)
        {
            scoreTracker.OnScoreChanged -= HandleScoreChanged;
            scoreTracker.OnNewBestScore -= HandleNewBestScore;
        }
        if (controller != null)
        {
            controller.OnGameOver -= HandleGameOver;
            controller.OnWon -= HandleWon;
            controller.OnGameRestarting -= HandleGameRestarting;
            controller.OnStateChanged -= HandleStateChanged;
        }
    }

    void HandleNewBestScore(int delay, int score) => RefreshLabels();

    void BuildHud()
    {
        var canvasGo = new GameObject("HUD Canvas");
        canvasRoot = canvasGo;
        canvasGo.transform.SetParent(transform, false);
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        canvasGo.AddComponent<GraphicRaycaster>();

        scoreLabel = CreateLabel(canvasGo.transform, "ScoreLabel", labelFontSize, labelColor, TextAnchor.UpperLeft,
            anchor: new Vector2(0, 1), pivot: new Vector2(0, 1), anchoredPos: new Vector2(20, -20), size: new Vector2(500, 40));

        delayLabel = CreateLabel(canvasGo.transform, "DelayLabel", labelFontSize, labelColor, TextAnchor.UpperRight,
            anchor: new Vector2(1, 1), pivot: new Vector2(1, 1), anchoredPos: new Vector2(-20, -20), size: new Vector2(500, 40));

        gameOverGroup = new GameObject("GameOverGroup");
        gameOverGroup.transform.SetParent(canvasGo.transform, false);
        var groupRt = gameOverGroup.AddComponent<RectTransform>();
        groupRt.anchorMin = new Vector2(0.5f, 0.5f);
        groupRt.anchorMax = new Vector2(0.5f, 0.5f);
        groupRt.pivot = new Vector2(0.5f, 0.5f);
        groupRt.anchoredPosition = Vector2.zero;
        groupRt.sizeDelta = new Vector2(800, 240);

        CreateLabel(gameOverGroup.transform, "GameOverHeadline", gameOverFontSize, gameOverColor, TextAnchor.MiddleCenter,
            anchor: new Vector2(0.5f, 1f), pivot: new Vector2(0.5f, 1f), anchoredPos: new Vector2(0, 0), size: new Vector2(800, 120))
            .text = "GAME OVER";

        CreateLabel(gameOverGroup.transform, "GameOverSubhead", labelFontSize, labelColor, TextAnchor.MiddleCenter,
            anchor: new Vector2(0.5f, 0f), pivot: new Vector2(0.5f, 0f), anchoredPos: new Vector2(0, 0), size: new Vector2(800, 80))
            .text = "press R to restart";

        gameOverGroup.SetActive(false);

        pausedGroup = new GameObject("PausedGroup");
        pausedGroup.transform.SetParent(canvasGo.transform, false);
        var pausedRt = pausedGroup.AddComponent<RectTransform>();
        pausedRt.anchorMin = new Vector2(0.5f, 0.5f);
        pausedRt.anchorMax = new Vector2(0.5f, 0.5f);
        pausedRt.pivot = new Vector2(0.5f, 0.5f);
        pausedRt.anchoredPosition = Vector2.zero;
        pausedRt.sizeDelta = new Vector2(800, 240);

        CreateLabel(pausedGroup.transform, "PausedHeadline", gameOverFontSize, labelColor, TextAnchor.MiddleCenter,
            anchor: new Vector2(0.5f, 1f), pivot: new Vector2(0.5f, 1f), anchoredPos: new Vector2(0, 0), size: new Vector2(800, 120))
            .text = "PAUSED";

        CreateLabel(pausedGroup.transform, "PausedSubhead", labelFontSize, labelColor, TextAnchor.MiddleCenter,
            anchor: new Vector2(0.5f, 0f), pivot: new Vector2(0.5f, 0f), anchoredPos: new Vector2(0, 0), size: new Vector2(800, 80))
            .text = "press Escape to resume";

        pausedGroup.SetActive(false);

        wonGroup = new GameObject("WonGroup");
        wonGroup.transform.SetParent(canvasGo.transform, false);
        var wonRt = wonGroup.AddComponent<RectTransform>();
        wonRt.anchorMin = new Vector2(0.5f, 0.5f);
        wonRt.anchorMax = new Vector2(0.5f, 0.5f);
        wonRt.pivot = new Vector2(0.5f, 0.5f);
        wonRt.anchoredPosition = Vector2.zero;
        wonRt.sizeDelta = new Vector2(900, 240);

        CreateLabel(wonGroup.transform, "WonHeadline", gameOverFontSize, winColor, TextAnchor.MiddleCenter,
            anchor: new Vector2(0.5f, 1f), pivot: new Vector2(0.5f, 1f), anchoredPos: new Vector2(0, 0), size: new Vector2(900, 120))
            .text = "YOU FILLED THE BOARD";

        CreateLabel(wonGroup.transform, "WonSubhead", labelFontSize, labelColor, TextAnchor.MiddleCenter,
            anchor: new Vector2(0.5f, 0f), pivot: new Vector2(0.5f, 0f), anchoredPos: new Vector2(0, 0), size: new Vector2(900, 80))
            .text = "press R to play again";

        wonGroup.SetActive(false);
    }

    Text CreateLabel(Transform parent, string name, int fontSize, Color color, TextAnchor textAlign,
        Vector2 anchor, Vector2 pivot, Vector2 anchoredPos, Vector2 size)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = pivot;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;
        var text = go.AddComponent<Text>();
        text.alignment = textAlign;
        text.fontSize = fontSize;
        text.color = color;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        return text;
    }

    void HandleScoreChanged(int score) => RefreshLabels();
    void HandleGameOver() { if (gameOverGroup != null) gameOverGroup.SetActive(true); }
    void HandleWon() { if (wonGroup != null) wonGroup.SetActive(true); }
    void HandleGameRestarting()
    {
        if (gameOverGroup != null) gameOverGroup.SetActive(false);
        if (pausedGroup != null) pausedGroup.SetActive(false);
        if (wonGroup != null) wonGroup.SetActive(false);
    }
    void HandleStateChanged(GameController.State state)
    {
        SyncVisibility();
        if (pausedGroup != null) pausedGroup.SetActive(state == GameController.State.Paused);
    }

    void SyncVisibility()
    {
        if (canvasRoot == null) return;
        bool show = controller == null || controller.CurrentState != GameController.State.TitleScreen;
        canvasRoot.SetActive(show);
    }

    void RefreshLabels()
    {
        int delay = snake != null ? snake.controlDelay : 0;
        int score = scoreTracker != null ? scoreTracker.Score : 0;
        int best = HighScoreStore.GetBest(delay);
        if (scoreLabel != null) scoreLabel.text = "Score: " + score + "    Best: " + best;
        if (delayLabel != null) delayLabel.text = "Delay: " + delay;
    }
}
