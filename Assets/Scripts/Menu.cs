#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#endif

public class Menu : MonoBehaviour
{
    public InputField NameInput;
    public Text HighScoreText;

    void Start()
    {
        DataManager.Instance.LoadHighScore();
        HighScoreText.text = "Best Score : " + DataManager.Instance.bestPlayerName + " : " + DataManager.Instance.highScore;
    }

    public void StartGame()
    {
        DataManager.Instance.currentPlayerName = NameInput.text;
        SceneManager.LoadScene(1);
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }
}