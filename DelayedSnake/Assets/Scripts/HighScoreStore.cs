using UnityEngine;

public static class HighScoreStore
{
    const string KeyPrefix = "DelayedSnake.BestScore.Delay";

    public static int GetBest(int delay) => PlayerPrefs.GetInt(KeyPrefix + delay, 0);

    public static bool TrySetBest(int delay, int score)
    {
        if (score <= GetBest(delay)) return false;
        PlayerPrefs.SetInt(KeyPrefix + delay, score);
        PlayerPrefs.Save();
        return true;
    }
}
