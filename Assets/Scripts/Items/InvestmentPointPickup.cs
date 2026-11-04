using UnityEngine;

public class InvestmentPointPickup : MonoBehaviour
{
    [SerializeField] private int amount = 1;
    [SerializeField] private float spinSpeed = 90f;   // degrees per second

    void Update()
    {
        transform.Rotate(Vector3.up * spinSpeed * Time.deltaTime, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        PlayerStats stats = other.GetComponent<PlayerStats>();
        if (stats == null) return;   // only the player can collect it

        stats.AddInvestmentPoints(amount);
        Destroy(gameObject);
    }
}