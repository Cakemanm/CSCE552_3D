using UnityEngine;

public class GiveInvestmentPoints : PickupEffect
{
    [SerializeField] private int amount = 1;

    public override bool Apply(GameObject player)
    {
        PlayerStats stats = player.GetComponent<PlayerStats>();
        if (stats == null) return false;

        stats.AddInvestmentPoints(amount);
        return true;
    }
}
