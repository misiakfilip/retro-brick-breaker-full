using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class ScoreEntry
{
    public string playerName;
    public int score;
}

[System.Serializable]
public class Scoreboard
{
    public List<ScoreEntry> entries = new List<ScoreEntry>();
}

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;
    private const string SCOREBOARD_KEY = "scoreboard";
    private const string LAST_LEVEL_KEY = "last_level";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
            Destroy(gameObject);
    }

    public void SaveProgress(int level)
    {
        PlayerPrefs.SetInt(LAST_LEVEL_KEY, level);
        PlayerPrefs.Save();
    }

    public int LoadProgress()
    {
        return PlayerPrefs.GetInt(LAST_LEVEL_KEY, 1);
    }

    public void SaveScore(string playerName, int score)
    {
        Scoreboard sb = LoadScoreboard();
        sb.entries.Add(new ScoreEntry { playerName = playerName, score = score });
        sb.entries.Sort((a, b) => b.score.CompareTo(a.score)); // sort malejąco
        if (sb.entries.Count > 10)
            sb.entries.RemoveRange(10, sb.entries.Count - 10);

        string json = JsonUtility.ToJson(sb);
        PlayerPrefs.SetString(SCOREBOARD_KEY, json);
        PlayerPrefs.Save();
    }

    public Scoreboard LoadScoreboard()
    {
        if (!PlayerPrefs.HasKey(SCOREBOARD_KEY))
            return new Scoreboard();

        string json = PlayerPrefs.GetString(SCOREBOARD_KEY);
        return JsonUtility.FromJson<Scoreboard>(json);
    }
}
