using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private int maxHealth = 10;

    public int CurrentHealth { get; private set; }
    public int MaxHealth => maxHealth;
    public bool IsDead => CurrentHealth <= 0;

    // Other scripts subscribe to these to react (flash, sound, death...)
    public event Action Damaged;
    public event Action Died;

    public bool IsInvulnerable { get; set; }

    [SerializeField] private float invincibilityAfterHit = 0f;   // player ~0.6, enemies 0

    private float invincibleUntil;

    public float InvincibilityAfterHit => invincibilityAfterHit;

    void Awake()
    {
        CurrentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (IsDead || IsInvulnerable || Time.time < invincibleUntil) return;

        CurrentHealth = Mathf.Max(CurrentHealth - amount, 0);
        invincibleUntil = Time.time + invincibilityAfterHit;
        Damaged?.Invoke();

        if (IsDead) Died?.Invoke();
    }

    public void Heal(int amount)
    {
        if (IsDead) return;
        CurrentHealth = Mathf.Min(CurrentHealth + amount, maxHealth);
    }

    public void ResetHealth()
    {
        CurrentHealth = maxHealth;
    }

    public void SetMaxHealth(int newMax)
    {
        int gained = newMax - maxHealth;
        maxHealth = newMax;

        if (gained > 0 && !IsDead)
            CurrentHealth += gained;

        CurrentHealth = Mathf.Min(CurrentHealth, maxHealth);
    }

    // Testing
    [ContextMenu("Test: Take 1 Damage")]
    void TestDamage()
    {
        TakeDamage(1);
    }

    [ContextMenu("Test: Heal 1")]
    void TestHeal()
    {
        Heal(1);
    }
}