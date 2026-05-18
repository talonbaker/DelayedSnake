using System.Collections.Generic;

public class SnakeInputBuffer
{
    readonly Queue<SnakeHead.Direction> queue = new Queue<SnakeHead.Direction>();

    public int Delay { get; set; }
    public int Count => queue.Count;

    public SnakeInputBuffer(int delay = 0) { Delay = delay; }

    public SnakeHead.Direction? Push(SnakeHead.Direction pressed, SnakeHead.Direction currentFacing)
    {
        SnakeHead.Direction previous = queue.Count > 0 ? PeekLast() : currentFacing;
        if (AreOpposite(pressed, previous)) return null;

        queue.Enqueue(pressed);
        if (queue.Count > Delay) return queue.Dequeue();
        return null;
    }

    public void Clear() => queue.Clear();

    SnakeHead.Direction PeekLast()
    {
        SnakeHead.Direction last = default;
        foreach (var d in queue) last = d;
        return last;
    }

    public static bool AreOpposite(SnakeHead.Direction a, SnakeHead.Direction b)
    {
        return (a == SnakeHead.Direction.Up && b == SnakeHead.Direction.Down)
            || (a == SnakeHead.Direction.Down && b == SnakeHead.Direction.Up)
            || (a == SnakeHead.Direction.Left && b == SnakeHead.Direction.Right)
            || (a == SnakeHead.Direction.Right && b == SnakeHead.Direction.Left);
    }
}
