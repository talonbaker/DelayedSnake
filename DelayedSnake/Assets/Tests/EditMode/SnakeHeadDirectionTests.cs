using NUnit.Framework;
using UnityEngine;

public class SnakeHeadDirectionTests
{
    [Test]
    public void DirectionToVector_MapsAllFourCompasses()
    {
        Assert.AreEqual(Vector3.up,    SnakeHead.DirectionToVector(SnakeHead.Direction.Up));
        Assert.AreEqual(Vector3.down,  SnakeHead.DirectionToVector(SnakeHead.Direction.Down));
        Assert.AreEqual(Vector3.left,  SnakeHead.DirectionToVector(SnakeHead.Direction.Left));
        Assert.AreEqual(Vector3.right, SnakeHead.DirectionToVector(SnakeHead.Direction.Right));
    }

    [Test]
    public void DirectionToZRotation_HasUpFacingAtZero()
    {
        Assert.AreEqual(0f,    SnakeHead.DirectionToZRotation(SnakeHead.Direction.Up));
        Assert.AreEqual(-90f,  SnakeHead.DirectionToZRotation(SnakeHead.Direction.Right));
        Assert.AreEqual(180f,  SnakeHead.DirectionToZRotation(SnakeHead.Direction.Down));
        Assert.AreEqual(90f,   SnakeHead.DirectionToZRotation(SnakeHead.Direction.Left));
    }
}
