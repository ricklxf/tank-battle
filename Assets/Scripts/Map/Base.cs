using UnityEngine;

public class Base : MonoBehaviour
{
    public Sprite destroyedSprite;

    private SpriteRenderer _renderer;
    private bool _isDestroyed;

    void Awake()
    {
        _renderer = GetComponent<SpriteRenderer>();
        tag = "Base";
    }

    public void Destroy()
    {
        if (_isDestroyed) return;
        _isDestroyed = true;

        if (destroyedSprite != null && _renderer != null)
            _renderer.sprite = destroyedSprite;

        AudioManager.Instance?.PlayExplosion();
        GameManager.Instance?.OnBaseDestroyed();
    }
}
