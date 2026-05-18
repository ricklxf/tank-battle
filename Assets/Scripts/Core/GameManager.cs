using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game Settings")]
    public int startingLives = 3;
    public int enemiesPerStage = 20;
    public float stageStartDelay = 2f;

    [Header("Spawn Points")]
    public Transform playerSpawnPoint;
    public Transform[] enemySpawnPoints;
    public Transform baseTransform;

    [Header("Prefabs")]
    public GameObject playerPrefab;
    public GameObject[] enemyPrefabs;

    public int CurrentStage { get; private set; } = 1;
    public int PlayerLives { get; private set; }
    public int EnemiesRemaining { get; private set; }
    public int EnemiesOnField { get; private set; }
    public bool IsGameOver { get; private set; }
    public bool IsGamePaused { get; private set; }

    private const int MaxEnemiesOnField = 4;
    private int _spawnIndex;
    private PlayerTank _playerTank;

    public event System.Action<int> OnLivesChanged;
    public event System.Action<int> OnEnemiesRemainingChanged;
    public event System.Action OnGameOver;
    public event System.Action OnStageClear;
    public event System.Action<int> OnStageChanged;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        PlayerLives = startingLives;
        StartStage(1);
    }

    public void StartStage(int stage)
    {
        CurrentStage = stage;
        EnemiesRemaining = enemiesPerStage + (stage - 1) * 5;
        EnemiesOnField = 0;
        _spawnIndex = 0;
        IsGameOver = false;

        OnStageChanged?.Invoke(stage);
        OnEnemiesRemainingChanged?.Invoke(EnemiesRemaining);

        StartCoroutine(StageStartRoutine());
    }

    IEnumerator StageStartRoutine()
    {
        UIManager.Instance?.ShowStageAnnouncement(CurrentStage);
        yield return new WaitForSeconds(stageStartDelay);

        SpawnPlayer();
        StartCoroutine(EnemySpawnRoutine());
    }

    void SpawnPlayer()
    {
        if (playerPrefab == null || playerSpawnPoint == null) return;

        GameObject go = Instantiate(playerPrefab, playerSpawnPoint.position, Quaternion.identity);
        _playerTank = go.GetComponent<PlayerTank>();
    }

    IEnumerator EnemySpawnRoutine()
    {
        while (EnemiesRemaining > 0 && !IsGameOver)
        {
            if (EnemiesOnField < MaxEnemiesOnField)
            {
                SpawnEnemy();
            }
            yield return new WaitForSeconds(GetSpawnInterval());
        }
    }

    float GetSpawnInterval()
    {
        return Mathf.Max(1f, 4f - CurrentStage * 0.3f);
    }

    void SpawnEnemy()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0) return;
        if (enemySpawnPoints == null || enemySpawnPoints.Length == 0) return;

        Transform spawnPoint = enemySpawnPoints[_spawnIndex % enemySpawnPoints.Length];
        _spawnIndex++;

        int prefabIndex = Random.Range(0, Mathf.Min(enemyPrefabs.Length, 1 + CurrentStage / 3));
        GameObject go = Instantiate(enemyPrefabs[prefabIndex], spawnPoint.position, Quaternion.identity);

        EnemiesRemaining--;
        EnemiesOnField++;
        OnEnemiesRemainingChanged?.Invoke(EnemiesRemaining);
    }

    public void OnEnemyDestroyed()
    {
        EnemiesOnField = Mathf.Max(0, EnemiesOnField - 1);

        if (EnemiesRemaining <= 0 && EnemiesOnField <= 0)
        {
            StartCoroutine(StageClearRoutine());
        }
    }

    IEnumerator StageClearRoutine()
    {
        OnStageClear?.Invoke();
        yield return new WaitForSeconds(3f);
        ScoreManager.Instance?.CalculateStageBonus(CurrentStage);
        yield return new WaitForSeconds(2f);
        StartStage(CurrentStage + 1);
    }

    public void OnPlayerDeath()
    {
        PlayerLives--;
        OnLivesChanged?.Invoke(PlayerLives);

        if (PlayerLives <= 0)
        {
            TriggerGameOver();
        }
        else
        {
            StartCoroutine(RespawnPlayerRoutine());
        }
    }

    IEnumerator RespawnPlayerRoutine()
    {
        yield return new WaitForSeconds(2f);
        SpawnPlayer();
    }

    public void OnBaseDestroyed()
    {
        TriggerGameOver();
    }

    void TriggerGameOver()
    {
        IsGameOver = true;
        StopAllCoroutines();
        OnGameOver?.Invoke();
    }

    public void PauseGame()
    {
        IsGamePaused = true;
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        IsGamePaused = false;
        Time.timeScale = 1f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        ScoreManager.Instance?.ResetScore();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
