using NUnit.Framework;
using D = SnakeHead.Direction;

public class SnakeInputBufferTests
{
    [Test]
    public void Delay0_ExecutesPressImmediately()
    {
        var buffer = new SnakeInputBuffer(0);
        Assert.AreEqual(D.Right, buffer.Push(D.Right, D.Up));
        Assert.AreEqual(D.Down, buffer.Push(D.Down, D.Right));
    }

    [Test]
    public void Delay1_BanksFirstPress_ThenExecutesEarlier()
    {
        var buffer = new SnakeInputBuffer(1);
        // First press is banked.
        Assert.IsNull(buffer.Push(D.Right, D.Up), "first press should bank");
        // Second press triggers execution of the FIRST press.
        Assert.AreEqual(D.Right, buffer.Push(D.Down, D.Up));
        // Third press triggers execution of the SECOND press.
        Assert.AreEqual(D.Down, buffer.Push(D.Left, D.Right));
    }

    [Test]
    public void Delay2_BanksFirstTwoPresses_ThenExecutesEarliest()
    {
        var buffer = new SnakeInputBuffer(2);
        Assert.IsNull(buffer.Push(D.Right, D.Up));
        Assert.IsNull(buffer.Push(D.Down, D.Up));
        Assert.AreEqual(D.Right, buffer.Push(D.Left, D.Up));
        Assert.AreEqual(D.Down, buffer.Push(D.Up, D.Right));
    }

    [Test]
    public void OppositePress_VsCurrentFacing_IsRejected()
    {
        var buffer = new SnakeInputBuffer(0);
        // Currently facing Up; pressing Down must not enqueue or execute.
        Assert.IsNull(buffer.Push(D.Down, D.Up));
        Assert.AreEqual(0, buffer.Count, "buffer should still be empty");
    }

    [Test]
    public void OppositePress_VsLastQueued_IsRejected_AtNonZeroDelay()
    {
        var buffer = new SnakeInputBuffer(1);
        // Bank Right while facing Up.
        Assert.IsNull(buffer.Push(D.Right, D.Up));
        // Now press Left, which is opposite of the queued Right. Should be rejected.
        Assert.IsNull(buffer.Push(D.Left, D.Up));
        Assert.AreEqual(1, buffer.Count, "rejected press should not enqueue");
    }

    [Test]
    public void Clear_EmptiesQueue()
    {
        var buffer = new SnakeInputBuffer(2);
        buffer.Push(D.Right, D.Up);
        buffer.Push(D.Down, D.Up);
        Assert.AreEqual(2, buffer.Count);
        buffer.Clear();
        Assert.AreEqual(0, buffer.Count);
    }

    [Test]
    public void AreOpposite_CoversAllAxes()
    {
        Assert.IsTrue(SnakeInputBuffer.AreOpposite(D.Up, D.Down));
        Assert.IsTrue(SnakeInputBuffer.AreOpposite(D.Down, D.Up));
        Assert.IsTrue(SnakeInputBuffer.AreOpposite(D.Left, D.Right));
        Assert.IsTrue(SnakeInputBuffer.AreOpposite(D.Right, D.Left));
        Assert.IsFalse(SnakeInputBuffer.AreOpposite(D.Up, D.Up));
        Assert.IsFalse(SnakeInputBuffer.AreOpposite(D.Up, D.Right));
        Assert.IsFalse(SnakeInputBuffer.AreOpposite(D.Down, D.Left));
    }

    [Test]
    public void DelayChange_AppliesOnNextPush()
    {
        var buffer = new SnakeInputBuffer(0);
        Assert.AreEqual(D.Right, buffer.Push(D.Right, D.Up));
        buffer.Delay = 1;
        Assert.IsNull(buffer.Push(D.Down, D.Right), "first push after switching to delay=1 should bank");
    }
}
