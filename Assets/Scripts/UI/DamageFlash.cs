using UnityEngine;
using UnityEngine.UI;

public class DamageFlash : MonoBehaviour
{
    [SerializeField] private Image flashImage;   // full-screen red image
    [SerializeField] private float maxAlpha = 0.35f;

    private Health health;
    private float alpha;

    void Awake()
    {
        health = GetComponent<Health>();
        SetAlpha(0f);
    }

    void OnEnable()
    {
        health.Damaged += Flash;
    }

    void OnDisable()
    {
        health.Damaged -= Flash;
    }

    void Flash()
    {
        alpha = maxAlpha;
    }

    void Update()
    {
        if (alpha <= 0f) return;

        // Fade out over exactly the invincibility window, so the flash shows when you're safe
        float fadeTime = Mathf.Max(health.InvincibilityAfterHit, 0.2f);
        alpha = Mathf.MoveTowards(alpha, 0f, maxAlpha / fadeTime * Time.deltaTime);
        SetAlpha(alpha);
    }

    void SetAlpha(float a)
    {
        Color c = flashImage.color;
        c.a = a;
        flashImage.color = c;
    }
}