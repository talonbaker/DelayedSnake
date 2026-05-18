using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class TitleScreenUI : MonoBehaviour
{
    [Header("Style")]
    public int titleFontSize = 96;
    public int subtitleFontSize = 32;
    public int promptFontSize = 28;
    public Color titleColor = new Color(0.1f, 0.1f, 0.1f, 1f);
    public Color subtitleColor = new Color(0.2f, 0.2f, 0.2f, 1f);
    public Color promptColor = new Color(0.35f, 0.35f, 0.35f, 1f);
    [Tooltip("Background tint behind the title — alpha controls how strongly it dims the playfield.")]
    public Color backdropColor = new Color(1f, 1f, 1f, 0.7f);

    [Header("Delay control")]
    [Range(0, 5)] public int minDelay = 0;
    [Range(0, 5)] public int maxDelay = 5;

    GameController controller;
    SnakeHead snake;

    GameObject overlay;
    Text delayValueLabel;
    Text bestLabel;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void EnsureExists()
    {
        if (FindAnyObjectByType<TitleScreenUI>() != null) return;
        var go = new GameObject("TitleScreenUI (auto)");
        go.AddComponent<TitleScreenUI>();
    }

    void Start()
    {
        controller = GameController.InstanceOrSpawn();
        snake = FindAnyObjectByType<SnakeHead>();

        BuildOverlay();

        if (controller != null) controller.OnStateChanged += HandleStateChanged;
        SyncOverlayVisibility();
        RefreshDelayLabel();
    }

    void OnDestroy()
    {
        if (controller != null) controller.OnStateChanged -= HandleStateChanged;
    }

    void Update()
    {
        if (controller == null || controller.CurrentState != GameController.State.TitleScreen) return;

        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
        {
            AdjustDelay(+1);
        }
        else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
        {
            AdjustDelay(-1);
        }
        else if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
        {
            controller.StartPlaying();
        }
    }

    void AdjustDelay(int delta)
    {
        if (snake == null) return;
        snake.controlDelay = Mathf.Clamp(snake.controlDelay + delta, minDelay, maxDelay);
        RefreshDelayLabel();
    }

    void HandleStateChanged(GameController.State state) => SyncOverlayVisibility();

    void SyncOverlayVisibility()
    {
        bool show = controller != null && controller.CurrentState == GameController.State.TitleScreen;
        if (overlay != null) overlay.SetActive(show);
        if (show) RefreshDelayLabel();
    }

    void RefreshDelayLabel()
    {
        if (snake == null) return;
        if (delayValueLabel != null) delayValueLabel.text = "input delay: " + snake.controlDelay;
        if (bestLabel != null)
        {
            int best = HighScoreStore.GetBest(snake.controlDelay);
            bestLabel.text = best > 0 ? ("best at this delay: " + best) : "best at this delay: —";
        }
    }

    void BuildOverlay()
    {
        var canvasGo = new GameObject("Title Canvas");
        canvasGo.transform.SetParent(transform, false);
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 200;
        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        canvasGo.AddComponent<GraphicRaycaster>();

        overlay = new GameObject("Overlay");
        overlay.transform.SetParent(canvasGo.transform, false);
        var overlayRt = overlay.AddComponent<RectTransform>();
        overlayRt.anchorMin = Vector2.zero;
        overlayRt.anchorMax = Vector2.one;
        overlayRt.offsetMin = Vector2.zero;
        overlayRt.offsetMax = Vector2.zero;

        var backdropGo = new GameObject("Backdrop");
        backdropGo.transform.SetParent(overlay.transform, false);
        var backRt = backdropGo.AddComponent<RectTransform>();
        backRt.anchorMin = Vector2.zero;
        backRt.anchorMax = Vector2.one;
        backRt.offsetMin = Vector2.zero;
        backRt.offsetMax = Vector2.zero;
        var backImg = backdropGo.AddComponent<Image>();
        backImg.color = backdropColor;

        CreateLabel(overlay.transform, "Title", titleFontSize, titleColor, FontStyle.Bold,
            anchor: new Vector2(0.5f, 0.5f), pivot: new Vector2(0.5f, 0.5f), pos: new Vector2(0, 200), size: new Vector2(1200, 160))
            .text = "DELAYED SNAKE";

        CreateLabel(overlay.transform, "Subtitle", subtitleFontSize, subtitleColor, FontStyle.Italic,
            anchor: new Vector2(0.5f, 0.5f), pivot: new Vector2(0.5f, 0.5f), pos: new Vector2(0, 100), size: new Vector2(1200, 60))
            .text = "queue your moves, watch them play back";

        delayValueLabel = CreateLabel(overlay.transform, "DelayValue", subtitleFontSize + 8, titleColor, FontStyle.Bold,
            anchor: new Vector2(0.5f, 0.5f), pivot: new Vector2(0.5f, 0.5f), pos: new Vector2(0, -20), size: new Vector2(800, 60));
        delayValueLabel.text = "input delay: 1";

        CreateLabel(overlay.transform, "DelayHint", promptFontSize, promptColor, FontStyle.Normal,
            anchor: new Vector2(0.5f, 0.5f), pivot: new Vector2(0.5f, 0.5f), pos: new Vector2(0, -70), size: new Vector2(800, 40))
            .text = "up / down to change";

        bestLabel = CreateLabel(overlay.transform, "BestLabel", promptFontSize, promptColor, FontStyle.Italic,
            anchor: new Vector2(0.5f, 0.5f), pivot: new Vector2(0.5f, 0.5f), pos: new Vector2(0, -120), size: new Vector2(800, 40));

        CreateLabel(overlay.transform, "StartPrompt", promptFontSize, promptColor, FontStyle.Normal,
            anchor: new Vector2(0.5f, 0.5f), pivot: new Vector2(0.5f, 0.5f), pos: new Vector2(0, -180), size: new Vector2(800, 60))
            .text = "press SPACE to play";
    }

    Text CreateLabel(Transform parent, string name, int fontSize, Color color, FontStyle style,
        Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = pivot;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        var text = go.AddComponent<Text>();
        text.alignment = TextAnchor.MiddleCenter;
        text.fontSize = fontSize;
        text.color = color;
        text.fontStyle = style;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        return text;
    }
}
