using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    [Header("Reach")]
    [SerializeField] private float range = 1.5f;       // how far in front of the camera the hit lands
    [SerializeField] private float hitRadius = 0.8f;   // how big the hit area is

    [Header("Timing")]
    [SerializeField] private float windUp = 0.1f;      // delay before the hit lands
    [SerializeField] private float cooldown = 0.45f;   // time between swings

    private Transform cameraTransform;
    private float nextAttackTime;
    private PlayerStats stats;

    // True while a swing is happening (useful later for blocking and parrying)
    public bool IsAttacking => Time.time < nextAttackTime;

    void Awake()
    {
        cameraTransform = GetComponentInChildren<Camera>().transform;
        stats = GetComponent<PlayerStats>();
    }

    public void OnAttack(InputValue value)
    {
        if (!enabled) return;
        if (!value.isPressed || IsAttacking) return;

        nextAttackTime = Time.time + cooldown;
        Invoke(nameof(DealDamage), windUp);
    }

    void DealDamage()
    {
        int damage = stats.RollDamage(out bool isCrit);   // one roll per swing

        Vector3 hitCenter = cameraTransform.position + cameraTransform.forward * range;
        Collider[] hits = Physics.OverlapSphere(hitCenter, hitRadius);

        foreach (Collider hit in hits)
        {
            Health target = hit.GetComponentInParent<Health>();
            if (target == null || target.gameObject == gameObject) continue;

            target.TakeDamage(damage);
            Debug.Log($"Hit {target.name} for {damage}" + (isCrit ? " (CRIT!)" : ""));
        }
    }

    // Shows the hit area in the Scene view when the player is selected
    void OnDrawGizmosSelected()
    {
        Camera cam = GetComponentInChildren<Camera>();
        if (cam == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(cam.transform.position + cam.transform.forward * range, hitRadius);
    }
}