using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public abstract class TankBase : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 3f;

    [Header("Shooting")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 0.5f;
    public int maxBulletsOnScreen = 1;

    [Header("Visuals")]
    public SpriteRenderer tankBodyRenderer;
    public SpriteRenderer tankTurretRenderer;

    protected Rigidbody2D Rb;
    protected bool CanFire = true;
    protected int ActiveBullets;

    protected Vector2 MoveDirection = Vector2.up;

    protected virtual void Awake()
    {
        Rb = GetComponent<Rigidbody2D>();
        Rb.gravityScale = 0f;
        Rb.freezeRotation = true;
        Rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
    }

    protected void Move(Vector2 direction)
    {
        if (direction == Vector2.zero)
        {
            Rb.linearVelocity = Vector2.zero;
            return;
        }

        MoveDirection = direction.normalized;
        AlignToDirection(MoveDirection);
        Rb.linearVelocity = MoveDirection * moveSpeed;
    }

    void AlignToDirection(Vector2 direction)
    {
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    protected void Fire()
    {
        if (!CanFire || ActiveBullets >= maxBulletsOnScreen) return;
        if (bulletPrefab == null || firePoint == null) return;

        GameObject bulletGo = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        Bullet bullet = bulletGo.GetComponent<Bullet>();
        if (bullet != null)
        {
            bullet.Owner = this;
            bullet.OnDestroyed += OnBulletDestroyed;
        }

        ActiveBullets++;
        AudioManager.Instance?.PlayShoot();
        StartCoroutine(FireCooldown());
    }

    void OnBulletDestroyed()
    {
        ActiveBullets = Mathf.Max(0, ActiveBullets - 1);
    }

    IEnumerator FireCooldown()
    {
        CanFire = false;
        yield return new WaitForSeconds(fireRate);
        CanFire = true;
    }

    public virtual void Die()
    {
        AudioManager.Instance?.PlayExplosion();
        SpawnExplosion();
        Destroy(gameObject);
    }

    void SpawnExplosion()
    {
        GameObject explosionPrefab = Resources.Load<GameObject>("Prefabs/Explosion");
        if (explosionPrefab != null)
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
    }
}
