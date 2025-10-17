using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class StartScreen : MonoBehaviour
{ 
    public TextMeshProUGUI lastLevelText;

    void Start()
    {
        int last = PlayerPrefs.GetInt("LastLevel", 1);
        lastLevelText.text = $"Last Level: {last}";
    }


    public void OnTapStart()
    {
        SceneManager.LoadScene("Game");
    }
}
