using UnityEngine;

public class PlayerHUD : MonoBehaviour
{
    [SerializeField] private Health health;
    [SerializeField] private PlayerStats stats;
    [SerializeField] private PipBar healthBar;
    [SerializeField] private PipBar actionPointBar;

    void Update()
    {
        healthBar.SetValue(health.CurrentHealth, health.MaxHealth);
        actionPointBar.SetValue(stats.CurrentActionPoints, stats.MaxActionPoints);
    }
}