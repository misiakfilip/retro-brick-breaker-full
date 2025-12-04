using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class ScoreboardUI : MonoBehaviour
{
    [SerializeField] private Text scoreboardText;
    private void Start()
    {
        if (scoreboardText == null)
        {
            Debug.LogError("ScoreboardText is not assigned!");
            return;
        }

        var sb = SaveManager.Instance?.LoadScoreboard();
        if (sb == null || sb.entries == null)
        {
            scoreboardText.text = "No scores yet\n";
            return;
        }

        scoreboardText.text = "TOP 10 scores:\n\n";

        int rank = 1;
        foreach (var entry in sb.entries)
        {
            scoreboardText.text += $"{rank}. {entry.playerName} - {entry.score}\n";
            rank++;
        }

        if (sb.entries.Count == 0)
            scoreboardText.text += "No scores yet.\n";
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
