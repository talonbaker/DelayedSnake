using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class FoodSpawner : MonoBehaviour
{
    public static FoodSpawner Instance { get; private set; }

    [Header("Sprite")]
    [Tooltip("Sprite used for each spawned food. The Eraser sprite fits the notebook theme.")]
    public Sprite foodSprite;
    public string foodSortingLayer = "Default";
    [Tooltip("Sorting order for the food sprite. Pick a value beneath the snake head so the snake renders over the food on the bite frame.")]
    public int foodSortingOrder = -2;

    [Header("References")]
    [Tooltip("Optional explicit reference. Leave empty to auto-discover by type.")]
    public GameController controller;
    [Tooltip("Optional explicit reference. Leave empty to auto-discover by type.")]
    public SnakeHead snake;

    [Header("Spawning")]
    [Tooltip("Random-seeking attempts before giving up and placing food at the playfield center.")]
    [Min(1)] public int maxSpawnAttempts = 100;

    Food activeFood;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void EnsureExists()
    {
        if (FindAnyObjectByType<FoodSpawner>() != null) return;
        var go = new GameObject("FoodSpawner (auto)");
        go.AddComponent<FoodSpawner>();
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        if (foodSprite == null) foodSprite = Resources.Load<Sprite>("Eraser");
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Start()
    {
        if (controller == null) controller = GameController.InstanceOrSpawn();
        if (snake == null) snake = FindAnyObjectByType<SnakeHead>();
        SpawnNext();
    }

    public bool TryEatAt(Vector3 worldPos)
    {
        if (activeFood == null) return false;
        if ((activeFood.transform.position - worldPos).sqrMagnitude > 1e-4f) return false;
        Destroy(activeFood.gameObject);
        activeFood = null;
        return true;
    }

    public void SpawnNext()
    {
        if (controller == null) return;

        Vector3 pos = PickSpawnPosition();
        var go = new GameObject("Food");
        go.transform.position = pos;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = foodSprite;
        sr.sortingLayerName = foodSortingLayer;
        sr.sortingOrder = foodSortingOrder;
        activeFood = go.AddComponent<Food>();
    }

    Vector3 PickSpawnPosition()
    {
        Vector2Int size = controller.playfieldSizeInCells;
        Vector2 center = controller.playfieldCenter;
        float cs = controller.cellSize;

        List<Vector3> occupied = snake != null
            ? new List<Vector3>(snake.GetOccupiedCells())
            : new List<Vector3>();

        for (int attempt = 0; attempt < maxSpawnAttempts; attempt++)
        {
            int ix = Random.Range(0, size.x);
            int iy = Random.Range(0, size.y);
            Vector3 candidate = CellIndexToWorld(ix, iy, center, size, cs);

            bool blocked = false;
            for (int i = 0; i < occupied.Count; i++)
            {
                if ((occupied[i] - candidate).sqrMagnitude < 1e-4f) { blocked = true; break; }
            }
            if (!blocked) return candidate;
        }

        return new Vector3(center.x, center.y, 0f);
    }

    public static Vector3 CellIndexToWorld(int ix, int iy, Vector2 center, Vector2Int sizeInCells, float cellSize)
    {
        float x = center.x + (ix - (sizeInCells.x - 1) * 0.5f) * cellSize;
        float y = center.y + (iy - (sizeInCells.y - 1) * 0.5f) * cellSize;
        return new Vector3(x, y, 0f);
    }
}
