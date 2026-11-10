using UnityEngine;

public class AbilityPickup : MonoBehaviour
{
    [SerializeField] private Ability ability;
    [SerializeField] private float spinSpeed = 90f;

    void Update()
    {
        transform.Rotate(Vector3.up * spinSpeed * Time.deltaTime, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        PlayerAbilities abilities = other.GetComponent<PlayerAbilities>();
        if (abilities == null) return;

        abilities.Unlock(ability);
        Destroy(gameObject);
    }
}