using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class LeaderboardEntry
{
    public string nick;
    public int score;
}

[Serializable]
public class LeaderboardData
{
    public List<LeaderboardEntry> entries =
        new List<LeaderboardEntry>();
}

public class LeaderboardManager : MonoBehaviour
{
    private const string SaveKey = "ShootingRange_TOP10";
    private const int MaxEntries = 10;

    private LeaderboardData data = new LeaderboardData();

    public IReadOnlyList<LeaderboardEntry> Entries => data.entries;

    private void Awake()
    {
        LoadScores();
    }

    public bool Qualifies(int score)
    {
        if (data.entries.Count < MaxEntries)
            return true;

        return score > data.entries[data.entries.Count - 1].score;
    }

    public bool AddScore(string nick, int score)
    {
        if (string.IsNullOrWhiteSpace(nick) || !Qualifies(score))
            return false;

        nick = nick.Trim();

        if (nick.Length > 10)
            nick = nick.Substring(0, 10);

        data.entries.Add(new LeaderboardEntry
        {
            nick = nick,
            score = score
        });

        data.entries.Sort((a, b) => b.score.CompareTo(a.score));

        if (data.entries.Count > MaxEntries)
            data.entries.RemoveRange(
                MaxEntries,
                data.entries.Count - MaxEntries
            );

        SaveScores();
        return true;
    }

    private void SaveScores()
    {
        string json = JsonUtility.ToJson(data);

        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();
    }

    private void LoadScores()
    {
        string json = PlayerPrefs.GetString(SaveKey, "");

        if (string.IsNullOrEmpty(json))
            return;

        LeaderboardData loaded =
            JsonUtility.FromJson<LeaderboardData>(json);

        if (loaded != null && loaded.entries != null)
        {
            data = loaded;
            data.entries.Sort((a, b) => b.score.CompareTo(a.score));
        }
    }
}