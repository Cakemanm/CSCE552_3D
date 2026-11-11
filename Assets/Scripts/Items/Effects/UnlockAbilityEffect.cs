using UnityEngine;

public class UnlockAbilityEffect : PickupEffect
{
    [SerializeField] private Ability ability;

    public override bool Apply(GameObject player)
    {
        PlayerAbilities abilities = player.GetComponent<PlayerAbilities>();
        if (abilities == null || abilities.Has(ability)) return false;   // already have it

        abilities.Unlock(ability);
        return true;
    }
}
