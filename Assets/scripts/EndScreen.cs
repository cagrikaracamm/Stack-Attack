using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class EndScreen : MonoBehaviour
{
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI levelText;

    void Start()
    {
        string outcome = PlayerPrefs.GetString("LastOutcome", "complete");
        int last = PlayerPrefs.GetInt("LastLevel", 1);

        if (outcome == "gameover")
            titleText.text = "Game Over";
        else
            titleText.text = "Level Complete!";

        levelText.text = $"Reached Level: {last}";
    }

    public void OnNextLevel()
    {
          
        SceneManager.LoadScene("Game"); 
    }

    public void OnRestartGame()
    {
        PlayerPrefs.SetInt("LastLevel", 1);
        PlayerPrefs.SetString("LastOutcome", "complete");
        SceneManager.LoadScene("Start");
    }
}
