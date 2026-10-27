using UnityEngine;

public class TrainingDummy : MonoBehaviour
{
    public Color hitColor = Color.red;
    public float flashTime = 0.1f;
    public float reviveDelay = 2f;

    private Health health;
    private Renderer rend;
    private Color normalColor;

    void Awake()
    {
        health = GetComponent<Health>();
        rend = GetComponentInChildren<Renderer>();
        normalColor = rend.material.color;
    }

    // listen for Health's events while active
    void OnEnable()
    {
        health.Damaged += OnDamaged;
        health.Died += OnDied;
    }

    void OnDisable()
    {
        health.Damaged -= OnDamaged;
        health.Died -= OnDied;
    }

    void OnDamaged(int amount)
    {
        Debug.Log(name + " took " + amount + " damage (" + health.CurrentHealth + " left)");
        rend.material.color = hitColor;
        CancelInvoke(nameof(ResetColor));
        Invoke(nameof(ResetColor), flashTime);
    }

    void ResetColor()
    {
        rend.material.color = normalColor;
    }

    void OnDied()
    {
        Debug.Log(name + " was destroyed");
        Invoke(nameof(Revive), reviveDelay);
    }

    void Revive()
    {
        health.Revive();
    }
}
