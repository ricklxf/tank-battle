using UnityEngine;

public class Wall : MonoBehaviour
{
    [Header("Wall Settings")]
    public bool isDestructible = true;
    public int health = 1;
    public Sprite[] damageSprites;

    private SpriteRenderer _renderer;
    private int _currentHealth;

    void Awake()
    {
        _renderer = GetComponent<SpriteRenderer>();
        _currentHealth = health;
        tag = isDestructible ? "BrickWall" : "Wall";
    }

    public void TakeDamage(int damage)
    {
        if (!isDestructible) return;

        _currentHealth -= damage;
        UpdateSprite();

        if (_currentHealth <= 0)
        {
            AudioManager.Instance?.PlayBrickBreak();
            Destroy(gameObject);
        }
    }

    void UpdateSprite()
    {
        if (damageSprites == null || damageSprites.Length == 0) return;
        int index = Mathf.Clamp(health - _currentHealth, 0, damageSprites.Length - 1);
        _renderer.sprite = damageSprites[index];
    }
}
