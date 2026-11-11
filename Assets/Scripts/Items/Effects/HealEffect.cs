using UnityEngine;

public class HealEffect : PickupEffect
{
    [SerializeField] private int amount = 2;

    public override bool Apply(GameObject player)
    {
        Health health = player.GetComponent<Health>();
        if (health == null || health.CurrentHealth >= health.MaxHealth) return false;   // already full

        health.Heal(amount);
        return true;
    }
}
