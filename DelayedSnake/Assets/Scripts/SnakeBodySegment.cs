using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class SnakeBodySegment : MonoBehaviour
{
    SnakeHead head;
    int chainIndex;
    SpriteRenderer spriteRenderer;

    public void Bind(SnakeHead head, int chainIndex)
    {
        this.head = head;
        this.chainIndex = chainIndex;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Refresh(List<Vector3> headHistory, List<SnakeHead.Direction> headExitDirs)
    {
        int historyIndex = headHistory.Count - chainIndex;
        if (historyIndex < 0 || historyIndex >= headHistory.Count) return;

        transform.position = headHistory[historyIndex];

        SnakeHead.Direction exitDir = headExitDirs[historyIndex];
        bool hasEntry = historyIndex > 0;
        SnakeHead.Direction entryDir = hasEntry ? headExitDirs[historyIndex - 1] : exitDir;
        bool isTail = chainIndex == headHistory.Count;

        if (isTail)
        {
            spriteRenderer.sprite = head.tailSprite;
            transform.rotation = Quaternion.Euler(0f, 0f, TailZRotation(exitDir));
        }
        else if (entryDir == exitDir)
        {
            spriteRenderer.sprite = head.straightBodySprite;
            transform.rotation = Quaternion.Euler(0f, 0f, StraightZRotation(exitDir));
        }
        else
        {
            spriteRenderer.sprite = head.cornerBodySprite;
            transform.rotation = Quaternion.Euler(0f, 0f, CornerZRotation(entryDir, exitDir));
        }
    }

    static float StraightZRotation(SnakeHead.Direction dir)
    {
        switch (dir)
        {
            case SnakeHead.Direction.Up:
            case SnakeHead.Direction.Down:
                return 0f;
            case SnakeHead.Direction.Left:
            case SnakeHead.Direction.Right:
                return 90f;
        }
        return 0f;
    }

    static float TailZRotation(SnakeHead.Direction exitDir)
    {
        return SnakeHead.DirectionToZRotation(exitDir);
    }

    static float CornerZRotation(SnakeHead.Direction entry, SnakeHead.Direction exit)
    {
        if ((entry == SnakeHead.Direction.Up && exit == SnakeHead.Direction.Right)
         || (entry == SnakeHead.Direction.Left && exit == SnakeHead.Direction.Down))
            return 0f;

        if ((entry == SnakeHead.Direction.Up && exit == SnakeHead.Direction.Left)
         || (entry == SnakeHead.Direction.Right && exit == SnakeHead.Direction.Down))
            return 90f;

        if ((entry == SnakeHead.Direction.Down && exit == SnakeHead.Direction.Left)
         || (entry == SnakeHead.Direction.Right && exit == SnakeHead.Direction.Up))
            return 180f;

        if ((entry == SnakeHead.Direction.Down && exit == SnakeHead.Direction.Right)
         || (entry == SnakeHead.Direction.Left && exit == SnakeHead.Direction.Up))
            return -90f;

        return 0f;
    }
}
