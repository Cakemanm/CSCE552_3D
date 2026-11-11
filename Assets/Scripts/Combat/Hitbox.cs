using System.Collections.Generic;
using UnityEngine;

// The part of an attack that DOES the hitting. Call Open() to make it active for a moment;
// it hits each Hurtbox inside it once. Used for sword swings, enemy attacks, slams...
public class Hitbox : MonoBehaviour
{
    [SerializeField] private Team team = Team.Player;
    [SerializeField] private Vector3 center = Vector3.zero;   // local offset
    [SerializeField] private Vector3 size = Vector3.one;      // local size

    // Announced for every hurtbox actually damaged (for logs, sounds, knockback later)
    public event System.Action<Hurtbox, int> HitLanded;

    private bool isOpen;
    private float closeTime;
    private int damage;
    private DamageType damageType;
    private HashSet<Hurtbox> alreadyHit = new HashSet<Hurtbox>();

    public void Open(int damage, DamageType damageType, float duration)
    {
        // "this.damage" is the field; plain "damage" is the value passed in
        this.damage = damage;
        this.damageType = damageType;
        closeTime = Time.time + duration;
        isOpen = true;
        alreadyHit.Clear();

        CheckHits();   // hit immediately, even if duration is 0
        Debug.Log($"Hitbox opened at {transform.position}, size {Vector3.Scale(size, transform.lossyScale)}");
    }

    void Update()
    {
        if (!isOpen) return;

        if (Time.time >= closeTime)
        {
            isOpen = false;
            return;
        }

        CheckHits();
    }

    void CheckHits()
    {
        // Convert the local box into a real-world position, size and rotation
        Vector3 worldCenter = transform.TransformPoint(center);
        Vector3 worldSize = Vector3.Scale(size, transform.lossyScale);
        Vector3 halfExtents = new Vector3(Mathf.Abs(worldSize.x), Mathf.Abs(worldSize.y), Mathf.Abs(worldSize.z)) * 0.5f;

        Collider[] hits = Physics.OverlapBox(worldCenter, halfExtents, transform.rotation,
                                     Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        foreach (Collider hit in hits)
        {
            Debug.Log("Hitbox overlaps: " + hit.name);
            Hurtbox hurtbox = hit.GetComponentInParent<Hurtbox>();

            // Add returns false if this hurtbox was already hit during this opening
            if (hurtbox == null || !alreadyHit.Add(hurtbox)) continue;

            if (hurtbox.ReceiveHit(damage, damageType, team))
                HitLanded?.Invoke(hurtbox, damage);
        }
    }

    // Draws the box in the Scene view: red while active, yellow otherwise
    void OnDrawGizmos()
    {
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = isOpen ? Color.red : new Color(1f, 0.9f, 0f, 0.5f);
        Gizmos.DrawWireCube(center, size);
    }
}
