using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[DefaultExecutionOrder(-100)]
public class SnakeHead : MonoBehaviour
{
    public enum Direction { Up, Down, Left, Right }

    [Header("Movement")]
    [Tooltip("World units per move.")]
    public float cellSize = 1f;
    [Tooltip("Number of body segments behind the head.")]
    [Min(1)] public int initialBodyLength = 3;
    [Tooltip("Direction the snake is facing when the scene loads.")]
    public Direction startingDirection = Direction.Up;

    [Header("Delayed Input")]
    [Tooltip("How many key presses the snake banks before it starts moving. " +
             "0 = standard snake (every press moves it). " +
             "1 = press your starting move and then the next move you want, and the snake will execute the starting move. " +
             "2+ = even longer pipeline.")]
    [Range(0, 5)] public int controlDelay = 1;

    [Header("Body Sprites")]
    public Sprite straightBodySprite;
    public Sprite cornerBodySprite;
    public Sprite tailSprite;

    [Header("Body Rendering")]
    public string bodySortingLayer = "Default";
    [Tooltip("Sorting order of the body segment nearest the head. Each subsequent segment is one lower.")]
    public int bodySortingOrderNearHead = -1;

    Queue<Direction> inputBuffer;
    List<Vector3> headPositionHistory;
    List<Direction> headExitDirectionHistory;
    List<SnakeBodySegment> body;
    Direction currentDirection;
    int currentBodyLength;

    public int CurrentBodyLength => currentBodyLength;
    public Direction CurrentDirection => currentDirection;
    public event System.Action OnGrew;

    [Header("References")]
    [Tooltip("Optional explicit reference. Leave empty to auto-discover by type.")]
    public GameController controller;

    void Start()
    {
        if (controller == null) controller = GameController.InstanceOrSpawn();

        currentDirection = startingDirection;
        currentBodyLength = initialBodyLength;
        ApplyHeadRotation();

        inputBuffer = new Queue<Direction>();
        headPositionHistory = new List<Vector3>();
        headExitDirectionHistory = new List<Direction>();
        body = new List<SnakeBodySegment>();

        Vector3 backStep = -DirectionToVector(currentDirection) * cellSize;
        for (int i = initialBodyLength; i >= 1; i--)
        {
            headPositionHistory.Add(transform.position + backStep * i);
            headExitDirectionHistory.Add(currentDirection);
        }

        for (int i = 1; i <= initialBodyLength; i++)
        {
            SpawnBodySegment(i);
        }

        RefreshBody();
    }

    void SpawnBodySegment(int chainIndex)
    {
        var go = new GameObject("SnakeBody_" + chainIndex);
        go.transform.SetParent(null, true);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sortingLayerName = bodySortingLayer;
        sr.sortingOrder = bodySortingOrderNearHead - (chainIndex - 1);
        var seg = go.AddComponent<SnakeBodySegment>();
        seg.Bind(this, chainIndex);
        body.Add(seg);
    }

    public IEnumerable<Vector3> GetOccupiedCells()
    {
        yield return transform.position;
        if (headPositionHistory == null) yield break;
        for (int i = 0; i < headPositionHistory.Count; i++) yield return headPositionHistory[i];
    }

    public void Grow()
    {
        currentBodyLength++;
        SpawnBodySegment(currentBodyLength);
        OnGrew?.Invoke();
    }

    void Update()
    {
        if (controller != null && controller.CurrentState == GameController.State.GameOver) return;

        Direction? pressed = ReadInput();
        if (!pressed.HasValue) return;

        Direction previous = inputBuffer.Count > 0 ? PeekLast(inputBuffer) : currentDirection;
        if (IsOpposite(pressed.Value, previous)) return;

        inputBuffer.Enqueue(pressed.Value);

        if (inputBuffer.Count > controlDelay)
        {
            ExecuteMove(inputBuffer.Dequeue());
        }
    }

    void ExecuteMove(Direction dir)
    {
        headPositionHistory.Add(transform.position);
        headExitDirectionHistory.Add(dir);

        currentDirection = dir;
        transform.position += DirectionToVector(dir) * cellSize;
        ApplyHeadRotation();

        if (FoodSpawner.Instance != null && FoodSpawner.Instance.TryEatAt(transform.position))
        {
            Grow();
        }

        while (headPositionHistory.Count > currentBodyLength)
        {
            headPositionHistory.RemoveAt(0);
            headExitDirectionHistory.RemoveAt(0);
        }

        RefreshBody();

        if (controller != null && (!controller.IsInBounds(transform.position) || DidHitOwnBody()))
        {
            controller.TriggerGameOver();
        }
    }

    bool DidHitOwnBody()
    {
        const float epsSqr = 1e-4f;
        Vector3 head = transform.position;
        for (int i = 0; i < headPositionHistory.Count; i++)
        {
            if ((headPositionHistory[i] - head).sqrMagnitude < epsSqr) return true;
        }
        return false;
    }

    void RefreshBody()
    {
        for (int i = 0; i < body.Count; i++)
        {
            body[i].Refresh(headPositionHistory, headExitDirectionHistory);
        }
    }

    void ApplyHeadRotation()
    {
        transform.rotation = Quaternion.Euler(0f, 0f, DirectionToZRotation(currentDirection));
    }

    static Direction? ReadInput()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) return Direction.Up;
        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) return Direction.Down;
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A)) return Direction.Left;
        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D)) return Direction.Right;
        return null;
    }

    static bool IsOpposite(Direction a, Direction b)
    {
        return (a == Direction.Up && b == Direction.Down)
            || (a == Direction.Down && b == Direction.Up)
            || (a == Direction.Left && b == Direction.Right)
            || (a == Direction.Right && b == Direction.Left);
    }

    static Direction PeekLast(Queue<Direction> q)
    {
        Direction last = default;
        foreach (var d in q) last = d;
        return last;
    }

    public static Vector3 DirectionToVector(Direction d)
    {
        switch (d)
        {
            case Direction.Up: return Vector3.up;
            case Direction.Down: return Vector3.down;
            case Direction.Left: return Vector3.left;
            case Direction.Right: return Vector3.right;
        }
        return Vector3.zero;
    }

    public static float DirectionToZRotation(Direction d)
    {
        switch (d)
        {
            case Direction.Up: return 0f;
            case Direction.Right: return -90f;
            case Direction.Down: return 180f;
            case Direction.Left: return 90f;
        }
        return 0f;
    }
}
