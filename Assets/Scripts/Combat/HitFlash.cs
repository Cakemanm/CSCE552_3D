using System.Collections.Generic;
using UnityEngine;

// Flashes a model a color for a moment whenever its Health takes damage.
// Works on any enemy (HostileAI, SlimeHostileAI, the dummy...) without changing their scripts.
public class HitFlash : MonoBehaviour
{
    [SerializeField] private Color flashColor = new Color(1f, 0.25f, 0.25f);
    [SerializeField] private float flashTime = 0.12f;

    private Health health;
    private List<Material> materials = new List<Material>();
    private List<Color> originalColors = new List<Color>();
    private float flashEndTime;
    private bool isFlashing;

    void Awake()
    {
        health = GetComponentInParent<Health>();

        // Collect every material on every part of the model.
        // ".materials" gives this object its own copies, so only THIS enemy flashes, not every enemy.
        foreach (Renderer rend in GetComponentsInChildren<Renderer>())
        {
            foreach (Material mat in rend.materials)
            {
                if (!mat.HasProperty("_BaseColor") && !mat.HasProperty("_Color")) continue;

                materials.Add(mat);
                originalColors.Add(mat.color);
            }
        }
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
        foreach (Material mat in materials)
            mat.color = flashColor;

        flashEndTime = Time.time + flashTime;
        isFlashing = true;
    }

    void Update()
    {
        if (!isFlashing || Time.time < flashEndTime) return;

        for (int i = 0; i < materials.Count; i++)
            materials[i].color = originalColors[i];

        isFlashing = false;
    }
}
