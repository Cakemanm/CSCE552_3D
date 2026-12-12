using UnityEngine;

// Holds the player's coins (or any currency)
public class PlayerWallet : MonoBehaviour
{
    [SerializeField] private int coins = 0;

    public int Coins => coins;

    public event System.Action<int> CoinsChanged;   // sends the new total

    public void Add(int amount)
    {
        coins += amount;
        CoinsChanged?.Invoke(coins);
        Debug.Log($"+{amount} coins (now {coins})");
    }

    public bool TrySpend(int amount)
    {
        if (coins < amount) return false;

        coins -= amount;
        CoinsChanged?.Invoke(coins);
        return true;
    }

    // Used when loading a save
    public void SetCoins(int amount)
    {
        coins = amount;
        CoinsChanged?.Invoke(coins);
    }

    public int getCoins() {
        return coins;
    }
}
