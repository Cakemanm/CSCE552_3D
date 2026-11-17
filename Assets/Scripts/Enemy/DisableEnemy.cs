using UnityEngine;

public class DisableEnemy : MonoBehaviour
{
    private Health health;

    void Awake()
    {
        health = GetComponent<Health>();
    }

    void OnEnable()
    {
        health.Died += Disable;
    }

    void OnDisable()
    {
        health.Died -= Disable;
    }

    void Disable()
    {
        Destroy(gameObject, 0.1f);
    }
}
