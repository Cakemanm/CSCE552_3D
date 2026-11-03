using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    [Header("Damage")]
    [SerializeField] private int damage = 3;

    [Header("Reach")]
    [SerializeField] private float range = 1.5f;       // how far in front of the camera the hit lands
    [SerializeField] private float hitRadius = 0.8f;   // how big the hit area is

    [Header("Timing")]
    [SerializeField] private float windUp = 0.1f;      // delay before the hit lands
    [SerializeField] private float cooldown = 0.45f;   // time between swings

    private Transform cameraTransform;
    private float nextAttackTime;

    // True while a swing is happening (useful later for blocking and parrying)
    public bool IsAttacking => Time.time < nextAttackTime;

    void Awake()
    {
        cameraTransform = GetComponentInChildren<Camera>().transform;
    }

    public void OnAttack(InputValue value)
    {
        if (!value.isPressed || IsAttacking) return;

        nextAttackTime = Time.time + cooldown;
        Invoke(nameof(DealDamage), windUp);
    }

    void DealDamage()
    {
        // Find every collider inside a sphere in front of the camera
        Vector3 hitCenter = cameraTransform.position + cameraTransform.forward * range;
        Collider[] hits = Physics.OverlapSphere(hitCenter, hitRadius);

        foreach (Collider hit in hits)
        {
            Health target = hit.GetComponentInParent<Health>();
            if (target == null || target.gameObject == gameObject) continue;   // skip non-targets and yourself

            target.TakeDamage(damage);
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