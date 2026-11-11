using UnityEngine;
using TMPro;

public class CoinDisplay : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI coinText;
    [SerializeField] private float popScale = 1.25f;    // how big it pops when coins change
    [SerializeField] private float popRecover = 8f;     // how fast it shrinks back

    private PlayerWallet wallet;

    void Awake()
    {
        // The Canvas is under the Player, so the wallet is found by searching upward
        wallet = GetComponentInParent<PlayerWallet>();
    }

    void OnEnable()
    {
        wallet.CoinsChanged += UpdateDisplay;
    }

    void OnDisable()
    {
        wallet.CoinsChanged -= UpdateDisplay;
    }

    void Start()
    {
        coinText.text = wallet.Coins.ToString();
    }

    void UpdateDisplay(int coins)
    {
        coinText.text = coins.ToString();
        transform.localScale = Vector3.one * popScale;   // pop
    }

    void Update()
    {
        // Shrink back to normal size (unscaled time, so it still works while paused)
        transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one, popRecover * Time.unscaledDeltaTime);
    }
}