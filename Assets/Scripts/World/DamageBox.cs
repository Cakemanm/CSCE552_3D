using UnityEngine;

public enum DamageType { Normal, Poison, Fire }

[RequireComponent(typeof(BoxCollider))]
public class DamageBox : MonoBehaviour
{
    [Header("Damage")]
    [SerializeField] private int damage = 1;
    [SerializeField] private DamageType damageType = DamageType.Normal;

    [Header("Slow")]
    [SerializeField, Range(0.1f, 1f)] private float slowMultiplier = 1f;   // 1 = no slow, 0.5 = half speed

    [Header("Detection")]
    [SerializeField] private float touchMargin = 0.1f;   // world units, so standing on top counts

    private BoxCollider box;

    void Awake()
    {
        box = GetComponent<BoxCollider>();
    }

    void Update()
    {
        GameObject player = FindTouchingPlayer();
        if (player == null) return;

        // Slowing happens even if the damage is resisted
        if (slowMultiplier < 1f)
            player.GetComponent<PlayerMovement>().ApplySlow(slowMultiplier);

        if (IsResisted(player)) return;

        // Called every frame, but the player's invincibility window acts as the cooldown
        player.GetComponent<Health>().TakeDamage(damage);
    }

    GameObject FindTouchingPlayer()
    {
        // A box matching this collider's real position, size and rotation, grown by the margin
        Vector3 center = transform.TransformPoint(box.center);
        Vector3 size = Vector3.Scale(box.size, transform.lossyScale);
        Vector3 halfExtents = new Vector3(Mathf.Abs(size.x), Mathf.Abs(size.y), Mathf.Abs(size.z)) * 0.5f
                              + Vector3.one * touchMargin;

        Collider[] hits = Physics.OverlapBox(center, halfExtents, transform.rotation);
        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Player"))
                return hit.gameObject;
        }
        return null;
    }

    bool IsResisted(GameObject player)
    {
        PlayerAbilities abilities = player.GetComponent<PlayerAbilities>();
        if (abilities == null) return false;

        switch (damageType)
        {
            case DamageType.Poison: return abilities.Has(Ability.PoisonResistance);
            case DamageType.Fire: return abilities.Has(Ability.FireResistance);
        }
        return false;
    }
}