using System.Collections;
using UnityEngine;

public enum EnemyType { Basic, Fast, Power, Armored }

[RequireComponent(typeof(TankHealth))]
public class EnemyTank : TankBase
{
    [Header("Enemy Settings")]
    public EnemyType enemyType = EnemyType.Basic;
    public int scoreValue = 100;
    public Color tankColor = Color.green;

    [Header("AI Settings")]
    public float directionChangeInterval = 2f;
    public float detectionRange = 8f;
    public float shootInterval = 1.5f;

    private TankHealth _health;
    private Transform _playerTransform;
    private Vector2 _currentDirection = Vector2.down;
    private float _directionTimer;
    private float _shootTimer;

    private static readonly Vector2[] Directions = { Vector2.up, Vector2.down, Vector2.left, Vector2.right };

    protected override void Awake()
    {
        base.Awake();
        _health = GetComponent<TankHealth>();
        _health.OnDead += OnDead;
        tag = "Enemy";

        ApplyTypeSettings();
    }

    void ApplyTypeSettings()
    {
        switch (enemyType)
        {
            case EnemyType.Basic:
                moveSpeed = 2f; fireRate = 1.5f; scoreValue = 100;
                break;
            case EnemyType.Fast:
                moveSpeed = 4f; fireRate = 1.0f; scoreValue = 200;
                break;
            case EnemyType.Power:
                moveSpeed = 2f; fireRate = 0.8f; maxBulletsOnScreen = 2; scoreValue = 300;
                break;
            case EnemyType.Armored:
                moveSpeed = 1.5f; fireRate = 2f; scoreValue = 400;
                break;
        }

        if (tankBodyRenderer != null)
            tankBodyRenderer.color = tankColor;
    }

    void Start()
    {
        _currentDirection = Directions[Random.Range(0, Directions.Length)];
        _directionTimer = directionChangeInterval;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            _playerTransform = player.transform;
    }

    void Update()
    {
        UpdatePlayerReference();
        UpdateAI();
        UpdateShooting();
    }

    void UpdatePlayerReference()
    {
        if (_playerTransform == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) _playerTransform = player.transform;
        }
    }

    void UpdateAI()
    {
        _directionTimer -= Time.deltaTime;

        if (_playerTransform != null)
        {
            float distToPlayer = Vector2.Distance(transform.position, _playerTransform.position);
            if (distToPlayer <= detectionRange)
            {
                ChasePlayer();
                return;
            }
        }

        Patrol();
    }

    void ChasePlayer()
    {
        Vector2 toPlayer = ((Vector2)_playerTransform.position - (Vector2)transform.position).normalized;

        float bestDot = -Mathf.Infinity;
        Vector2 bestDir = _currentDirection;
        foreach (var dir in Directions)
        {
            float dot = Vector2.Dot(toPlayer, dir);
            if (dot > bestDot)
            {
                bestDot = dot;
                bestDir = dir;
            }
        }

        if (_directionTimer <= 0f)
        {
            _currentDirection = bestDir;
            _directionTimer = directionChangeInterval * 0.5f;
        }

        Move(_currentDirection);
    }

    void Patrol()
    {
        if (_directionTimer <= 0f)
        {
            _currentDirection = Directions[Random.Range(0, Directions.Length)];
            _directionTimer = directionChangeInterval;
        }

        Move(_currentDirection);
    }

    void UpdateShooting()
    {
        _shootTimer -= Time.deltaTime;
        if (_shootTimer <= 0f)
        {
            TryShoot();
            _shootTimer = shootInterval + Random.Range(-0.3f, 0.5f);
        }
    }

    void TryShoot()
    {
        if (_playerTransform == null)
        {
            Fire();
            return;
        }

        Vector2 toPlayer = (Vector2)_playerTransform.position - (Vector2)transform.position;
        float angle = Vector2.Angle(_currentDirection, toPlayer);
        if (angle < 30f)
            Fire();
        else if (Random.value < 0.2f)
            Fire();
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Wall") || other.gameObject.CompareTag("Enemy"))
        {
            _currentDirection = Directions[Random.Range(0, Directions.Length)];
            _directionTimer = directionChangeInterval;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            Bullet bullet = other.GetComponent<Bullet>();
            if (bullet != null && bullet.Owner is PlayerTank)
                _health.TakeDamage(1);
        }
    }

    void OnDead()
    {
        ScoreManager.Instance?.AddScore(scoreValue);
        GameManager.Instance?.OnEnemyDestroyed();
        Die();
    }
}
