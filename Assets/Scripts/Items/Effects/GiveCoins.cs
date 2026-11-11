using UnityEngine;

public class GiveCoins : PickupEffect
{
    [SerializeField] private int amount = 1;

    public override bool Apply(GameObject player)
    {
        PlayerWallet wallet = player.GetComponent<PlayerWallet>();
        if (wallet == null) return false;

        wallet.Add(amount);
        return true;
    }
}
