using System.Collections.Generic;
using UnityEngine;

// The part of something that can BE hit. Every hit (sword, enemy attack, lava, poison)
// goes through here, so team checks and resistances live in one place.
public class Hurtbox : MonoBehaviour
{
    [SerializeField] private Team team = Team.Enemy;
    [SerializeField] private List<DamageType> immunities = new List<DamageType>();   // e.g. a fire monster: Fire

    private Health health;
    private PlayerAbilities abilities;   // only the player has this; null on enemies

    public Team Team => team;

    void Awake()
    {
        health = GetComponentInParent<Health>();
        abilities = GetComponentInParent<PlayerAbilities>();

        if (health == null)
            Debug.LogError($"{name} has a Hurtbox but no Health on it or its parents", this);
    }

    // Returns true if the hit actually did damage
    public bool ReceiveHit(int damage, DamageType type, Team attackerTeam)
    {
        if (health == null) return false;
        if (attackerTeam == team) return false;   // no friendly fire
        if (IsResistant(type)) return false;

        int before = health.CurrentHealth;
        health.TakeDamage(damage);
        return health.CurrentHealth < before;     // false if blocked by invincibility or dodge
    }

    bool IsResistant(DamageType type)
    {
        if (immunities.Contains(type)) return true;
        if (abilities == null) return false;

        // Abilities that grant resistances
        switch (type)
        {
            case DamageType.Poison: return abilities.Has(Ability.PoisonResistance);
            case DamageType.Fire:   return abilities.Has(Ability.FireResistance);
        }
        return false;
    }
}
