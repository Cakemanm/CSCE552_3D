using System.Collections.Generic;
using UnityEngine;

// Hurts whatever touches it, continuously (lava, poison clouds, spikes, an enemy's body).
// Replaces DamageBox. The target's invincibility after each hit acts as the cooldown.
[RequireComponent(typeof(BoxCollider))]
public class DamageZone : MonoBehaviour
{
    [Header("Damage")]
    [SerializeField] private int damage = 1;
    [SerializeField] private DamageType damageType = DamageType.Normal;
    [SerializeField] private Team affects = Team.Player;   // which side this hurts

    [Header("Slow")]
    [SerializeField, Range(0.1f, 1f)] private float slowMultiplier = 1f;   // 1 = no slow

    [Header("Detection")]
    [SerializeField] private float touchMargin = 0.1f;   // world units, so standing on top counts

    private BoxCollider box;
    private HashSet<Hurtbox> touchedThisFrame = new HashSet<Hurtbox>();

    void Awake()
    {
        box = GetComponent<BoxCollider>();
    }

    void Update()
    {
        touchedThisFrame.Clear();

        Vector3 worldCenter = transform.TransformPoint(box.center);
        Vector3 worldSize = Vector3.Scale(box.size, transform.lossyScale);
        Vector3 halfExtents = new Vector3(Mathf.Abs(worldSize.x), Mathf.Abs(worldSize.y), Mathf.Abs(worldSize.z)) * 0.5f
                              + Vector3.one * touchMargin;

        foreach (Collider hit in Physics.OverlapBox(worldCenter, halfExtents, transform.rotation))
        {
            Hurtbox hurtbox = hit.GetComponentInParent<Hurtbox>();
            if (hurtbox == null || hurtbox.Team != affects) continue;
            if (!touchedThisFrame.Add(hurtbox)) continue;   // one hit per target per frame

            // Slowing happens even if the damage is resisted
            if (slowMultiplier < 1f)
            {
                PlayerMovement movement = hurtbox.GetComponentInParent<PlayerMovement>();
                if (movement != null) movement.ApplySlow(slowMultiplier);
            }

            hurtbox.ReceiveHit(damage, damageType, Team.Neutral);
        }
    }
}
