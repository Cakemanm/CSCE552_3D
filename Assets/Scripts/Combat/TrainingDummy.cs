using UnityEngine;

[RequireComponent(typeof(Health))]
public class TrainingDummy : MonoBehaviour
{
    [SerializeField] private Color hitColor = Color.red;
    [SerializeField] private float flashTime = 0.1f;
    [SerializeField] private float resetDelay = 2f;

    private Health health;
    private Renderer rend;
    private Color normalColor;

    void Awake()
    {
        health = GetComponent<Health>();
        rend = GetComponentInChildren<Renderer>();
        normalColor = rend.material.color;
    }

    void OnEnable()
    {
        health.Damaged += Flash;
        health.Died += OnDied;
    }

    void OnDisable()
    {
        health.Damaged -= Flash;
        health.Died -= OnDied;
    }

    void Flash()
    {
        Debug.Log(name + " HP: " + health.CurrentHealth);
        rend.material.color = hitColor;
        Invoke(nameof(EndFlash), flashTime);
    }

    void EndFlash()
    {
        rend.material.color = normalColor;
    }

    void OnDied()
    {
        Debug.Log(name + " destroyed");
        Invoke(nameof(Revive), resetDelay);
    }

    void Revive()
    {
        health.ResetHealth();
    }
}