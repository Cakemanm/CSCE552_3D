using UnityEngine;
using UnityEngine.InputSystem;

// Casts a firebolt that costs Action Points. Requires the Firebolt ability to be unlocked.
public class PlayerFirebolt : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Projectile fireboltPrefab;
    [SerializeField] private Transform castPoint;   // a child of the camera, slightly in front

    [Header("Cost and Damage")]
    [SerializeField] private int actionPointCost = 2;
    [SerializeField] private int baseDamage = 3;
    [SerializeField] private int damagePerInsight = 1;
    [SerializeField] private float cooldown = 0.6f;

    private PlayerStats stats;
    private PlayerAbilities abilities;
    private PlayerAttack playerAttack;
    private float nextCastTime;

    void Awake()
    {
        stats = GetComponent<PlayerStats>();
        abilities = GetComponent<PlayerAbilities>();
        playerAttack = GetComponent<PlayerAttack>();
    }

    public void OnCastSpell(InputValue value)
    {
        Debug.Log($"Cast pressed. Unlocked: {abilities.Has(Ability.Firebolt)}, AP: {stats.CurrentActionPoints}, enabled: {enabled}");
        if (!enabled || !value.isPressed) return;
        if (!abilities.Has(Ability.Firebolt)) return;
        if (Time.time < nextCastTime) return;

        if (!stats.TrySpendActionPoints(actionPointCost))
        {
            Debug.Log("Not enough AP");
            return;
        }

        nextCastTime = Time.time + cooldown;
        Cast();
    }

    void Cast()
    {
        int damage = baseDamage + stats.GetStat(Stat.Insight) * damagePerInsight;

        // Spawn facing the same way as the camera, so it flies where you're looking
        Projectile bolt = Instantiate(fireboltPrefab, castPoint.position, castPoint.rotation);
        bolt.Launch(damage, Team.Player);
        playerAttack.PlayCastSound();
    }
}
