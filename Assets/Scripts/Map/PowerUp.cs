using System.Collections;
using UnityEngine;

public enum PowerUpType { Tank, Star, Bomb, Shield, Shovel, Clock }

public class PowerUp : MonoBehaviour
{
    public PowerUpType powerUpType;
    public float duration = 10f;

    private float _blinkTimer;

    void Start()
    {
        tag = "PowerUp";
        StartCoroutine(AutoDestroyRoutine());
    }

    void Update()
    {
        _blinkTimer += Time.deltaTime;
        GetComponent<SpriteRenderer>().enabled = Mathf.Sin(_blinkTimer * 8f) > 0f;
    }

    IEnumerator AutoDestroyRoutine()
    {
        yield return new WaitForSeconds(duration);
        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        AudioManager.Instance?.PlayPowerUp();
        ApplyEffect(other.gameObject);
        Destroy(gameObject);
    }

    void ApplyEffect(GameObject player)
    {
        switch (powerUpType)
        {
            case PowerUpType.Tank:
                GameManager.Instance?.OnPlayerDeath();
                break;

            case PowerUpType.Star:
                var playerTank = player.GetComponent<PlayerTank>();
                if (playerTank != null)
                {
                    playerTank.moveSpeed = Mathf.Min(playerTank.moveSpeed + 1f, 6f);
                    playerTank.fireRate = Mathf.Max(playerTank.fireRate - 0.2f, 0.2f);
                }
                break;

            case PowerUpType.Bomb:
                foreach (var enemy in Object.FindObjectsByType<EnemyTank>(FindObjectsSortMode.None))
                    enemy.GetComponent<TankHealth>()?.TakeDamage(999);
                break;

            case PowerUpType.Shield:
                player.GetComponent<PlayerTank>()?.StartInvincibility();
                break;

            case PowerUpType.Clock:
                StartCoroutine(FreezeEnemies());
                break;
        }

        ScoreManager.Instance?.AddScore(500);
    }

    IEnumerator FreezeEnemies()
    {
        var enemies = Object.FindObjectsByType<EnemyTank>(FindObjectsSortMode.None);
        foreach (var e in enemies) e.enabled = false;
        yield return new WaitForSeconds(8f);
        foreach (var e in enemies) if (e != null) e.enabled = true;
    }
}
