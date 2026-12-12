using UnityEngine;
using TMPro;

public class GoldDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text goldText;
    [SerializeField] private PlayerWallet playerCoins;

    private void Start()
    {
        UpdateGoldDisplay();
    }

    private void Update()
    {
        UpdateGoldDisplay();
    }

    private void UpdateGoldDisplay()
    {
        if (playerCoins.getCoins() != null && goldText != null)
        {
            goldText.text = playerCoins.getCoins().ToString();
        }
    }
}