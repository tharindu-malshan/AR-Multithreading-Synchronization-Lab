using UnityEngine;

public static class LabProgress
{
    public const int Count = 5;
    public static event System.Action<int, int, System.Action> Result;
    const string Last = "ARLab.Last";
    static string Key(int id, string field) => $"ARLab.{id}.{field}";
    static string Legacy(int id) => id <= 2 ? $"Module{id}ChallengeScore" : $"Module{id}ChallengeBestScore";

    public static void ImportScores()
    {
        for (int i = 1; i <= Count; i++)
        {
            if (PlayerPrefs.HasKey(Key(i, "best")) || !PlayerPrefs.HasKey(Legacy(i))) continue;
            int score = PlayerPrefs.GetInt(Legacy(i));
            // Module 1 used to have three questions. Preserve its original denominator.
            int total = i == 1 ? 3 : 5;
            PlayerPrefs.SetInt(Key(i, "total"), total);
            PlayerPrefs.SetInt(Key(i, "best"), score);
            PlayerPrefs.SetInt(Key(i, "attempts"), 1);
            Advance(i, score == total ? 100 : 75);
        }
    }

    public static int Percent(int id) => PlayerPrefs.GetInt(Key(id, "progress"));
    public static int Best(int id) => PlayerPrefs.GetInt(Key(id, "best"));
    public static int Total(int id) => PlayerPrefs.GetInt(Key(id, "total"), 5);
    public static int Attempts(int id) => PlayerPrefs.GetInt(Key(id, "attempts"));
    public static int Stars(int score, int total) =>
        score == total ? 3 : score * 5 >= total * 3 ? 2 : score > 0 ? 1 : 0;

    public static void Select(int id)
    {
        PlayerPrefs.SetInt(Last, id);
        PlayerPrefs.Save();
    }

    public static int Resume()
    {
        int last = PlayerPrefs.GetInt(Last, 1);
        for (int offset = 0; offset < Count; offset++)
        {
            int id = (last - 1 + offset) % Count + 1;
            if (Percent(id) < 100) return id;
        }
        return 1;
    }

    public static void Advance(int id, int value)
    {
        if (value <= Percent(id)) return;
        PlayerPrefs.SetInt(Key(id, "progress"), value);
        PlayerPrefs.Save();
    }

    public static void Attempt(int id)
    {
        PlayerPrefs.SetInt(Key(id, "attempts"), Attempts(id) + 1);
        if (Percent(id) < 75) Advance(id, 75);
        else PlayerPrefs.Save();
    }

    public static void Finish(int id, int score, System.Action retry)
    {
        if (score * Total(id) >= Best(id) * 5)
        {
            PlayerPrefs.SetInt(Key(id, "best"), score);
            PlayerPrefs.SetInt(Key(id, "total"), 5);
        }
        if (score == 5) Advance(id, 100);
        PlayerPrefs.Save();
        Result?.Invoke(id, score, retry);
    }

    public static void Reset()
    {
        PlayerPrefs.DeleteKey(Last);
        for (int i = 1; i <= Count; i++)
        {
            foreach (string field in new[] { "best", "total", "attempts", "progress" })
                PlayerPrefs.DeleteKey(Key(i, field));
            PlayerPrefs.DeleteKey(Legacy(i));
        }
        PlayerPrefs.Save();
    }
}
