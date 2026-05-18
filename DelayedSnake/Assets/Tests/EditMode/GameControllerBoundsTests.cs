using NUnit.Framework;
using UnityEngine;

public class GameControllerBoundsTests
{
    static readonly Vector2 Origin = Vector2.zero;
    static readonly Vector2Int Twenty1By15 = new Vector2Int(21, 15);
    const float CellSize = 1f;

    [Test]
    public void Origin_IsInside_DefaultPlayfield()
    {
        Assert.IsTrue(GameController.IsInBounds(Vector3.zero, Origin, Twenty1By15, CellSize));
    }

    [Test]
    public void HeadAtCornerCell_IsInside_DefaultPlayfield()
    {
        // 21x15 centered at origin -> corner cell center is at (10, 7).
        var pos = new Vector3(10f, 7f, 0f);
        Assert.IsTrue(GameController.IsInBounds(pos, Origin, Twenty1By15, CellSize),
            "Corner cell center should count as in-bounds.");
    }

    [Test]
    public void HeadOneCellPastEdge_IsOutside()
    {
        var justPast = new Vector3(11f, 0f, 0f);
        Assert.IsFalse(GameController.IsInBounds(justPast, Origin, Twenty1By15, CellSize));
    }

    [Test]
    public void HeadAtNegativeCorner_IsInside()
    {
        var pos = new Vector3(-10f, -7f, 0f);
        Assert.IsTrue(GameController.IsInBounds(pos, Origin, Twenty1By15, CellSize));
    }

    [Test]
    public void OffsetPlayfield_RecentersBounds()
    {
        var center = new Vector2(5, 5);
        // 21x15 centered at (5,5) -> right edge cell center at (15, 5)
        Assert.IsTrue(GameController.IsInBounds(new Vector3(15, 5, 0), center, Twenty1By15, CellSize));
        Assert.IsFalse(GameController.IsInBounds(new Vector3(16, 5, 0), center, Twenty1By15, CellSize));
    }

    [Test]
    public void DoubleCellSize_DoublesReach()
    {
        // 21x15 cells of cellSize 2 -> corner cell center is at (20, 14)
        Assert.IsTrue(GameController.IsInBounds(new Vector3(20, 14, 0), Origin, Twenty1By15, 2f));
        Assert.IsFalse(GameController.IsInBounds(new Vector3(22, 0, 0), Origin, Twenty1By15, 2f));
    }
}
