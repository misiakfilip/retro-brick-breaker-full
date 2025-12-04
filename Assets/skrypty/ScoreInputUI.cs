using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ScoreInputUI : MonoBehaviour
{
    public InputField nameInput;
    public Text finalScoreText;

    private int finalScore;

    private void Start()
    {
        finalScore = PlayerPrefs.GetInt("lastScore", 0);
        finalScoreText.text = "Twój wynik: " + finalScore;
    }

    public void OnSubmit()
    {
        string playerName = nameInput.text;
        if (string.IsNullOrEmpty(playerName))
            playerName = "Anon";

        SaveManager.Instance.SaveScore(playerName, finalScore);
        SceneManager.LoadScene("Tabela");
    }
}
