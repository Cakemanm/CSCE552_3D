using UnityEngine;

public class GiveAP : PickupEffect
{
    [SerializeField] private int amount = 1;

    public override bool Apply(GameObject player)
    {
        PlayerStats stats = player.GetComponent<PlayerStats>();
        if (stats == null || stats.CurrentActionPoints >= stats.MaxActionPoints) return false;

        stats.RestoreActionPoints(amount);
        return true;
    }
}
