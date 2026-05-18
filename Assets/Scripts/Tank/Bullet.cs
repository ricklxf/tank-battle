using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    [Header("Settings")]
    public float speed = 10f;
    public int damage = 1;
    public float lifetime = 3f;

    public TankBase Owner { get; set; }
    public event System.Action OnDestroyed;

    private Rigidbody2D _rb;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.gravityScale = 0f;
        tag = "Bullet";
    }

    void Start()
    {
        _rb.linearVelocity = transform.up * speed;
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.isTrigger) return;

        if (other.CompareTag("BrickWall"))
        {
            other.GetComponent<Wall>()?.TakeDamage(damage);
            DestroyBullet();
        }
        else if (other.CompareTag("Wall"))
        {
            DestroyBullet();
        }
        else if (other.CompareTag("Player") && !(Owner is PlayerTank))
        {
            other.GetComponent<TankHealth>()?.TakeDamage(damage);
            DestroyBullet();
        }
        else if (other.CompareTag("Enemy") && Owner is PlayerTank)
        {
            other.GetComponent<TankHealth>()?.TakeDamage(damage);
            DestroyBullet();
        }
        else if (other.CompareTag("Base"))
        {
            other.GetComponent<Base>()?.Destroy();
            DestroyBullet();
        }
        else if (other.CompareTag("Bullet"))
        {
            DestroyBullet();
        }
    }

    void DestroyBullet()
    {
        OnDestroyed?.Invoke();
        Destroy(gameObject);
    }

    void OnDestroy()
    {
        OnDestroyed?.Invoke();
    }
}
