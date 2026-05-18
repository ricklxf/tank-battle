using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuUI : MonoBehaviour
{
    public Button startButton;
    public Button quitButton;
    public TextMeshProUGUI highScoreText;

    void Start()
    {
        startButton?.onClick.AddListener(StartGame);
        quitButton?.onClick.AddListener(QuitGame);

        int hi = PlayerPrefs.GetInt("TankBattle_HighScore", 0);
        if (highScoreText != null) highScoreText.text = $"HI-SCORE: {hi:D6}";
    }

    void StartGame() => SceneManager.LoadScene("GameScene");
    void QuitGame() => Application.Quit();
}
