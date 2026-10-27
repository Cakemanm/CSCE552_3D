using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    public Transform cameraTransform;
    public int damage = 3;
    public float range = 2.5f;
    public float hitRadius = 0.5f;
    public float attackCooldown = 0.4f;

    private float nextAttackTime;

    void Awake()
    {
        if (cameraTransform == null)
            cameraTransform = GetComponentInChildren<Camera>().transform;
    }

    public void OnAttack(InputValue value)
    {
        Debug.Log("attack input: " + value.isPressed);
        if (!value.isPressed || Time.time < nextAttackTime) return;

        nextAttackTime = Time.time + attackCooldown;
        Swing();
    }

    void Swing()
    {
        // sweep a sphere forward from the camera and keep track of what it touches
        RaycastHit[] hits = Physics.SphereCastAll(cameraTransform.position, hitRadius, cameraTransform.forward, range);
        HashSet<Health> alreadyHit = new HashSet<Health>();

        foreach (RaycastHit hit in hits)
        {
            Debug.Log("swing touched: " + hit.collider.name);
            Health target = hit.collider.GetComponentInParent<Health>();
            if (target == null || target.transform == transform) continue; // skip non-targets and yourself

            if (alreadyHit.Add(target)) // add returns false if its already in the set
                target.TakeDamage(damage);
        }
    }

    // draws the attack reach in the scene view when the player is selected
    void OnDrawGizmosSelected()
    {
        if (cameraTransform == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(cameraTransform.position + cameraTransform.forward * range, hitRadius);
    }
}
