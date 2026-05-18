using NUnit.Framework;
using UnityEngine;

public class HighScoreStoreTests
{
    // Pick delay values that are unlikely to collide with real player progress.
    const int Delay = 99;
    const int OtherDelay = 98;

    [SetUp]
    public void ClearKeys()
    {
        PlayerPrefs.DeleteKey("DelayedSnake.BestScore.Delay" + Delay);
        PlayerPrefs.DeleteKey("DelayedSnake.BestScore.Delay" + OtherDelay);
        PlayerPrefs.Save();
    }

    [TearDown]
    public void ClearKeysAgain() => ClearKeys();

    [Test]
    public void GetBest_DefaultsToZero_WhenUnset()
    {
        Assert.AreEqual(0, HighScoreStore.GetBest(Delay));
    }

    [Test]
    public void TrySetBest_WritesWhenHigher_ReturnsTrue()
    {
        Assert.IsTrue(HighScoreStore.TrySetBest(Delay, 7));
        Assert.AreEqual(7, HighScoreStore.GetBest(Delay));
    }

    [Test]
    public void TrySetBest_SkipsLowerOrEqual_ReturnsFalse()
    {
        HighScoreStore.TrySetBest(Delay, 7);
        Assert.IsFalse(HighScoreStore.TrySetBest(Delay, 5));
        Assert.IsFalse(HighScoreStore.TrySetBest(Delay, 7));
        Assert.AreEqual(7, HighScoreStore.GetBest(Delay));
    }

    [Test]
    public void DifferentDelays_HaveIndependentBests()
    {
        HighScoreStore.TrySetBest(Delay, 12);
        HighScoreStore.TrySetBest(OtherDelay, 3);
        Assert.AreEqual(12, HighScoreStore.GetBest(Delay));
        Assert.AreEqual(3, HighScoreStore.GetBest(OtherDelay));
    }

    [Test]
    public void TrySetBest_ZeroOrNegativeOnEmpty_DoesNotPromote()
    {
        // Tied with default zero -> not "higher" -> should be rejected.
        Assert.IsFalse(HighScoreStore.TrySetBest(Delay, 0));
        Assert.AreEqual(0, HighScoreStore.GetBest(Delay));
    }
}
