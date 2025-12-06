using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

// Define a struct to hold the necessary historical data for each move
public struct MoveData
{
    public Vector3 position;
    public DIRECTION direction;
}

public enum DIRECTION
{
    UP,
    DOWN,
    LEFT,
    RIGHT
}

public class SnakeHead : MonoBehaviour
{
    public DIRECTION directionFrom;
    public DIRECTION directionTo; // Kept for consistency, but directionFrom drives movement

    public float moveAmount = 1F;
    public int bodyLength = 3;

    // --- DELAYED CONTROL VARIABLES ---
    [Header("Control Settings")]
    public int controlDelay = 1;
    private DIRECTION nextDirection;
    private bool isDirectionLocked; // Locks input until the current move is processed
    private Queue<MoveData> moveHistory;

    [Header("Body References")]
    public GameObject bodySegmentPrefab; // ASSIGN THIS IN THE INSPECTOR!
    private List<SnakeBodySegment> bodySegments;

    void Start()
    {
        directionFrom = DIRECTION.UP;
        directionTo = DIRECTION.UP;
        nextDirection = DIRECTION.UP;
        isDirectionLocked = false;

        moveHistory = new Queue<MoveData>();
        bodySegments = new List<SnakeBodySegment>();

        // Pre-populate history for body placement
        Vector3 initialPos = this.transform.position;
        for (int i = 0; i < bodyLength + controlDelay; i++)
        {
            moveHistory.Enqueue(new MoveData { position = initialPos - transform.up * i * moveAmount, direction = DIRECTION.UP });
        }

        InstantiateBody();
    }

    void InstantiateBody()
    {
        SnakeBodySegment previousSegment = null;

        for (int i = 1; i <= bodyLength; i++)
        {
            GameObject segmentGO = Instantiate(bodySegmentPrefab, this.transform.position, Quaternion.identity);

            SnakeBodySegment segmentScript = segmentGO.GetComponent<SnakeBodySegment>();
            if (segmentScript == null)
            {
                Debug.LogError("FATAL ERROR: SnakeBodySegment script missing from prefab root!");
                return;
            }

            segmentScript.historyDelay = i + controlDelay;
            segmentScript.SetHistory(moveHistory);

            // Linking the segments (chain of command)
            if (previousSegment != null)
            {
                previousSegment.nextSegment = segmentScript;
            }

            previousSegment = segmentScript;
            bodySegments.Add(segmentScript);
        }
    }

    // Input and Movement Execution (Turn-Based Logic)
    void Update()
    {
        // 1. Check for and queue input
        HandleInput();

        // 2. Execute the move cycle ONLY if a key was just pressed (isDirectionLocked is TRUE)
        if (isDirectionLocked)
        {
            // A. Store the Head's current state *before* moving
            moveHistory.Enqueue(new MoveData { position = this.transform.position, direction = directionFrom });

            // B. Update directions and move the head
            directionFrom = nextDirection; // New confirmed direction of travel
            MoveHead();

            // C. Execute Body Movement
            if (moveHistory.Count > bodyLength + controlDelay)
            {
                moveHistory.Dequeue();
                if (bodySegments.Count > 0)
                {
                    bodySegments[0].ExecuteMove(); // Command flows to the first segment
                }
            }

            // D. Unlock input after the full move cycle is complete
            isDirectionLocked = false;
        }

        directionTo = nextDirection;
    }

    // Helper function to check both Arrow Keys and WASD
    bool CheckKey(KeyCode arrowKey, KeyCode wasdKey)
    {
        return Input.GetKeyUp(arrowKey) || Input.GetKeyUp(wasdKey);
    }

    // Reads input and queues the next direction
    void HandleInput()
    {
        // Block new input if a move is pending execution
        if (!isDirectionLocked)
        {
            // UP
            if (CheckKey(KeyCode.UpArrow, KeyCode.W) && directionFrom != DIRECTION.DOWN)
            {
                nextDirection = DIRECTION.UP;
                isDirectionLocked = true;
            }
            // DOWN
            else if (CheckKey(KeyCode.DownArrow, KeyCode.S) && directionFrom != DIRECTION.UP)
            {
                nextDirection = DIRECTION.DOWN;
                isDirectionLocked = true;
            }
            // LEFT
            else if (CheckKey(KeyCode.LeftArrow, KeyCode.A) && directionFrom != DIRECTION.RIGHT)
            {
                nextDirection = DIRECTION.LEFT;
                isDirectionLocked = true;
            }
            // RIGHT
            else if (CheckKey(KeyCode.RightArrow, KeyCode.D) && directionFrom != DIRECTION.LEFT)
            {
                nextDirection = DIRECTION.RIGHT;
                isDirectionLocked = true;
            }
        }
    }

    void MoveHead()
    {
        Vector3 newPosition = this.transform.position;
        Vector3 newRotation = new Vector3(90, 0, 0); // Base 3D Quad rotation (X=90 to face camera)

        switch (directionFrom)
        {
            case DIRECTION.UP:
                newPosition.y += moveAmount;
                newRotation.z = 0;
                break;
            case DIRECTION.DOWN:
                newPosition.y -= moveAmount;
                newRotation.z = 180;
                break;
            case DIRECTION.LEFT:
                newPosition.x -= moveAmount;
                newRotation.z = 90;
                break;
            case DIRECTION.RIGHT:
                newPosition.x += moveAmount;
                newRotation.z = -90;
                break;
        }

        this.transform.position = newPosition;
        this.transform.eulerAngles = newRotation;
    }

    void FixedUpdate() { }

    public int getBodyLength()
    {
        return this.bodyLength;
    }
}