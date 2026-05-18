using UnityEngine;

[RequireComponent(typeof(TankHealth))]
public class PlayerTank : TankBase
{
    private TankHealth _health;
    private bool _isInvincible;
    private float _invincibleTimer;
    private const float InvincibleDuration = 2f;

    protected override void Awake()
    {
        base.Awake();
        _health = GetComponent<TankHealth>();
        _health.OnDead += OnDead;
        tag = "Player";
    }

    void Start()
    {
        StartInvincibility();
    }

    void Update()
    {
        HandleMovement();
        HandleFire();
        UpdateInvincibility();
    }

    void HandleMovement()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector2 direction = Vector2.zero;

        if (v > 0) direction = Vector2.up;
        else if (v < 0) direction = Vector2.down;
        else if (h > 0) direction = Vector2.right;
        else if (h < 0) direction = Vector2.left;

        Move(direction);
    }

    void HandleFire()
    {
        if (Input.GetButton("Fire1"))
            Fire();
    }

    void UpdateInvincibility()
    {
        if (!_isInvincible) return;

        _invincibleTimer -= Time.deltaTime;
        if (_invincibleTimer <= 0f)
        {
            _isInvincible = false;
            SetRendererVisibility(true);
        }
        else
        {
            bool visible = Mathf.Sin(Time.time * 20f) > 0f;
            SetRendererVisibility(visible);
        }
    }

    void SetRendererVisibility(bool visible)
    {
        if (tankBodyRenderer != null) tankBodyRenderer.enabled = visible;
        if (tankTurretRenderer != null) tankTurretRenderer.enabled = visible;
    }

    public void StartInvincibility()
    {
        _isInvincible = true;
        _invincibleTimer = InvincibleDuration;
    }

    void OnDead()
    {
        GameManager.Instance?.OnPlayerDeath();
        Die();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (_isInvincible) return;

        if (other.CompareTag("Bullet"))
        {
            Bullet bullet = other.GetComponent<Bullet>();
            if (bullet != null && !(bullet.Owner is PlayerTank))
                _health.TakeDamage(1);
        }
    }
}
