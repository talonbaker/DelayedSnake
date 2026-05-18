using NUnit.Framework;
using UnityEngine;

public class FoodSpawnerCellMathTests
{
    static readonly Vector2 Origin = Vector2.zero;

    [Test]
    public void OddSize_CenterCell_LandsAtCenter()
    {
        // 21x15 centered at origin: center cell is (10, 7).
        var pos = FoodSpawner.CellIndexToWorld(10, 7, Origin, new Vector2Int(21, 15), 1f);
        Assert.AreEqual(0f, pos.x, 1e-4f);
        Assert.AreEqual(0f, pos.y, 1e-4f);
    }

    [Test]
    public void OddSize_CornerCells_LandAtPlusMinusHalfMinusHalf()
    {
        // 21x15 at origin, cellSize 1. Min corner (0,0) -> (-10, -7). Max corner (20,14) -> (10, 7).
        var min = FoodSpawner.CellIndexToWorld(0, 0, Origin, new Vector2Int(21, 15), 1f);
        var max = FoodSpawner.CellIndexToWorld(20, 14, Origin, new Vector2Int(21, 15), 1f);
        Assert.AreEqual(-10f, min.x, 1e-4f);
        Assert.AreEqual(-7f, min.y, 1e-4f);
        Assert.AreEqual(10f, max.x, 1e-4f);
        Assert.AreEqual(7f, max.y, 1e-4f);
    }

    [Test]
    public void EvenSize_HasNoCellAtOrigin_OffsetByHalf()
    {
        // 20 wide, even -> cell centers at half-integer offsets in [-9.5, 9.5].
        // index 9 -> 9 - 9.5 = -0.5; index 10 -> 0.5.
        var left = FoodSpawner.CellIndexToWorld(9, 0, Origin, new Vector2Int(20, 14), 1f);
        var right = FoodSpawner.CellIndexToWorld(10, 0, Origin, new Vector2Int(20, 14), 1f);
        Assert.AreEqual(-0.5f, left.x, 1e-4f);
        Assert.AreEqual(0.5f, right.x, 1e-4f);
    }

    [Test]
    public void OffsetCenter_TranslatesAllCells()
    {
        var center = new Vector2(100, -50);
        var pos = FoodSpawner.CellIndexToWorld(10, 7, center, new Vector2Int(21, 15), 1f);
        Assert.AreEqual(100f, pos.x, 1e-4f);
        Assert.AreEqual(-50f, pos.y, 1e-4f);
    }

    [Test]
    public void DoubleCellSize_DoublesSpacing()
    {
        // 21x15 cells of size 2 -> index (10, 7) center, index (11, 7) right one cell at (2, 0).
        var c = FoodSpawner.CellIndexToWorld(10, 7, Origin, new Vector2Int(21, 15), 2f);
        var r = FoodSpawner.CellIndexToWorld(11, 7, Origin, new Vector2Int(21, 15), 2f);
        Assert.AreEqual(0f, c.x, 1e-4f);
        Assert.AreEqual(2f, r.x, 1e-4f);
    }
}
