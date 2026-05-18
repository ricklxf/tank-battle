using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("HUD")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;
    public TextMeshProUGUI livesText;
    public TextMeshProUGUI stageText;
    public TextMeshProUGUI enemiesRemainingText;

    [Header("Panels")]
    public GameObject hudPanel;
    public GameObject gameOverPanel;
    public GameObject stageClearPanel;
    public GameObject pausePanel;
    public GameObject stageAnnouncementPanel;

    [Header("Game Over")]
    public TextMeshProUGUI gameOverScoreText;
    public TextMeshProUGUI gameOverHighScoreText;
    public Button restartButton;
    public Button menuButton;

    [Header("Stage Clear")]
    public TextMeshProUGUI stageClearText;
    public TextMeshProUGUI bonusText;

    [Header("Stage Announcement")]
    public TextMeshProUGUI stageAnnouncementText;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        SubscribeToEvents();
        HideAllPanels();
        ShowHUD(true);
        UpdateScoreDisplay(0);

        restartButton?.onClick.AddListener(() => GameManager.Instance?.RestartGame());
        menuButton?.onClick.AddListener(() => GameManager.Instance?.GoToMainMenu());
    }

    void SubscribeToEvents()
    {
        if (GameManager.Instance == null) return;

        GameManager.Instance.OnLivesChanged += UpdateLives;
        GameManager.Instance.OnEnemiesRemainingChanged += UpdateEnemiesRemaining;
        GameManager.Instance.OnGameOver += ShowGameOver;
        GameManager.Instance.OnStageClear += ShowStageClear;
        GameManager.Instance.OnStageChanged += UpdateStage;

        ScoreManager.Instance?.OnScoreChanged.Invoke(0);
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.OnScoreChanged += UpdateScoreDisplay;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            TogglePause();
    }

    void HideAllPanels()
    {
        gameOverPanel?.SetActive(false);
        stageClearPanel?.SetActive(false);
        pausePanel?.SetActive(false);
        stageAnnouncementPanel?.SetActive(false);
    }

    public void ShowHUD(bool show)
    {
        hudPanel?.SetActive(show);
    }

    public void UpdateScoreDisplay(int score)
    {
        if (scoreText != null) scoreText.text = $"SCORE\n{score:D6}";
        if (highScoreText != null && ScoreManager.Instance != null)
            highScoreText.text = $"HI-SCORE\n{ScoreManager.Instance.HighScore:D6}";
    }

    public void UpdateLives(int lives)
    {
        if (livesText != null) livesText.text = $"LIVES\n{lives}";
    }

    public void UpdateEnemiesRemaining(int count)
    {
        if (enemiesRemainingText != null) enemiesRemainingText.text = $"ENEMY\n{count:D2}";
    }

    public void UpdateStage(int stage)
    {
        if (stageText != null) stageText.text = $"STAGE\n{stage:D2}";
    }

    public void ShowStageAnnouncement(int stage)
    {
        stageAnnouncementPanel?.SetActive(true);
        if (stageAnnouncementText != null)
            stageAnnouncementText.text = $"STAGE  {stage}";
        StartCoroutine(HideAnnouncementRoutine());
    }

    IEnumerator HideAnnouncementRoutine()
    {
        yield return new WaitForSeconds(1.8f);
        stageAnnouncementPanel?.SetActive(false);
    }

    public void ShowGameOver()
    {
        gameOverPanel?.SetActive(true);
        if (gameOverScoreText != null && ScoreManager.Instance != null)
            gameOverScoreText.text = $"SCORE: {ScoreManager.Instance.CurrentScore:D6}";
        if (gameOverHighScoreText != null && ScoreManager.Instance != null)
            gameOverHighScoreText.text = $"HI-SCORE: {ScoreManager.Instance.HighScore:D6}";
        AudioManager.Instance?.PlayGameOver();
    }

    public void ShowStageClear()
    {
        stageClearPanel?.SetActive(true);
        if (stageClearText != null && GameManager.Instance != null)
            stageClearText.text = $"STAGE {GameManager.Instance.CurrentStage}\nCOMPLETE!";
        AudioManager.Instance?.PlayStageClear();
        StartCoroutine(HideStageClearRoutine());
    }

    IEnumerator HideStageClearRoutine()
    {
        yield return new WaitForSeconds(4f);
        stageClearPanel?.SetActive(false);
    }

    public void ShowBonusPoints(int bonus)
    {
        if (bonusText != null)
        {
            bonusText.text = $"BONUS! +{bonus}";
            bonusText.gameObject.SetActive(true);
            StartCoroutine(HideBonusRoutine());
        }
    }

    IEnumerator HideBonusRoutine()
    {
        yield return new WaitForSeconds(2f);
        bonusText?.gameObject.SetActive(false);
    }

    void TogglePause()
    {
        if (GameManager.Instance == null) return;

        if (GameManager.Instance.IsGamePaused)
        {
            GameManager.Instance.ResumeGame();
            pausePanel?.SetActive(false);
        }
        else
        {
            GameManager.Instance.PauseGame();
            pausePanel?.SetActive(true);
        }
    }
}
