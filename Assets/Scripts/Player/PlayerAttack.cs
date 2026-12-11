using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;

// Swings the sword: waits for the wind-up, then opens the sword's Hitbox for a moment
public class PlayerAttack : MonoBehaviour
{
    [Header("Hitbox")]
    [SerializeField] private Hitbox swordHitbox;   // a child of the camera, in front of you

    [Header("Timing")]
    [SerializeField] private float windUp = 0.1f;      // delay before the hit
    [SerializeField] private float activeTime = 0.1f;  // how long the hitbox stays open
    [SerializeField] private float cooldown = 0.45f;   // time between swings

    [Header("Animation")]
    [SerializeField] private Animator anim;   // the animator that controls the sword swing animation

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] castSounds;
    [SerializeField] private AudioClip[] swingSounds;

    private PlayerStats stats;
    private float nextAttackTime;
    private bool lastSwingWasCrit;

    public bool IsAttacking => Time.time < nextAttackTime;

    void Awake()
    {
        stats = GetComponent<PlayerStats>();
    }

    void OnEnable()
    {
        swordHitbox.HitLanded += OnHitLanded;
    }

    void OnDisable()
    {
        swordHitbox.HitLanded -= OnHitLanded;
    }

    public void OnAttack(InputValue value)
    {
        if (!enabled || !value.isPressed || IsAttacking) return;

        StartCoroutine(ResetAttackAnimation());
        nextAttackTime = Time.time + cooldown;
        Invoke(nameof(Swing), windUp);
    }

    void Swing()
    {       
        Debug.Log("Swing");
        int damage = stats.RollDamage(out lastSwingWasCrit);   // one roll per swing
        swordHitbox.Open(damage, DamageType.Normal, activeTime);
        PlaySwingSound();
    }

    void OnHitLanded(Hurtbox target, int damage)
    {
        Debug.Log($"Hit {target.name} for {damage}" + (lastSwingWasCrit ? " (CRIT!)" : ""));
    }

    IEnumerator ResetAttackAnimation()
    {
        anim.SetTrigger("Attack");
        anim.ResetTrigger("Idle");

        yield return new WaitForSeconds(anim.GetCurrentAnimatorStateInfo(0).length);

        anim.SetTrigger("Idle");
        anim.ResetTrigger("Attack");
    }
    
    public void PlaySwingSound()
    {
        if (audioSource != null && swingSounds.Length > 0)
        {
            int randIndex = Random.Range(0, swingSounds.Length);
            audioSource.PlayOneShot(swingSounds[randIndex]);
        }
    }

    public void PlayCastSound()
    {
        if (audioSource != null && castSounds.Length > 0)
        {
            int randIndex = Random.Range(0, castSounds.Length);
            audioSource.PlayOneShot(castSounds[randIndex]);
        }
    }
}
