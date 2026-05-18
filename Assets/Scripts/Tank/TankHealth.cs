using UnityEngine;

public class TankHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 1;

    public int CurrentHealth { get; private set; }
    public int MaxHealth => maxHealth;

    public event System.Action<int, int> OnHealthChanged;
    public event System.Action OnDead;

    void Awake()
    {
        CurrentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        CurrentHealth -= damage;
        CurrentHealth = Mathf.Max(0, CurrentHealth);
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);

        if (CurrentHealth <= 0)
            OnDead?.Invoke();
    }

    public void Heal(int amount)
    {
        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }
}
