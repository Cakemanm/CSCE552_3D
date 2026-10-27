using UnityEngine;
using System;

public class Health : MonoBehaviour
{
    public int maxHealth = 10;

    public int CurrentHealth {  get; private set; }
    public bool IsDead => CurrentHealth <= 0;

    public event Action<int> Damaged; // sends how much dmg was taken
    public event Action Died;

    void Awake()
    {
        CurrentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (IsDead) return;

        CurrentHealth = Mathf.Max(CurrentHealth - amount, 0);
        Damaged?.Invoke(amount);

        if (IsDead) Died?.Invoke();
    }

    public void Heal(int amount)
    {
        if (IsDead) return;
        CurrentHealth = Mathf.Min(CurrentHealth + amount, maxHealth);
    }

    public void Revive()
    {
        CurrentHealth = maxHealth;
    }
}
