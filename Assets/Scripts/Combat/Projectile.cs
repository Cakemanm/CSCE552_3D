using UnityEngine;

// Anything that flies and hits: the player's firebolt, a skeleton's arrow, a goblin's spear.
// Needs a Rigidbody and a Collider on the same object.
[RequireComponent(typeof(Rigidbody))]
public class Projectile : MonoBehaviour
{
    [Header("Damage")]
    [SerializeField] private Team team = Team.Enemy;
    [SerializeField] private int damage = 2;
    [SerializeField] private DamageType damageType = DamageType.Normal;

    [Header("Flight")]
    [SerializeField] private float speed = 0f;      // > 0: flies straight forward at this speed (firebolt)
                                                    // 0: whoever fired it moves it (HostileAI's AddForce)
    [SerializeField] private float lifetime = 5f;   // disappears after this many seconds

    [Header("Impact")]
    [SerializeField] private GameObject impactEffect;   // optional: spawned where it hits

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;   // fast things don't skip through walls
        GetComponent<Collider>().isTrigger = true;
    }

    void Start()
    {
        if (speed > 0f)
        {
            rb.useGravity = false;
            rb.linearVelocity = transform.forward * speed;
        }

        Destroy(gameObject, lifetime);
    }

    // Lets the caster set damage and team, e.g. so the firebolt scales with Insight
    public void Launch(int damage, Team team)
    {
        this.damage = damage;
        this.team = team;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.isTrigger) return;   // fly through pickups, damage zones and other projectiles
        if (other.gameObject.layer == LayerMask.NameToLayer("Ground")) Impact();   // destroy on ground layer

        Hurtbox hurtbox = other.GetComponentInParent<Hurtbox>();
        if (hurtbox != null)
        {
            if (hurtbox.Team == team) return;   // fly through your own side (including whoever fired it)
            hurtbox.ReceiveHit(damage, damageType, team);
        }

        Impact();   // hit something: an enemy, the player, or a wall
    }

    void Impact()
    {
        if (impactEffect != null)
            Instantiate(impactEffect, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }
}
