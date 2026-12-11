using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class HostileAI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private NavMeshAgent navAgent;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Rigidbody enemyRb;
    [SerializeField] private Animator anim;

    [Header("Layers")]
    [SerializeField] private LayerMask terrainLayer;
    [SerializeField] private LayerMask playerLayerMask;

    [Header("Patrol Settings")]
    [SerializeField] private float patrolRadius = 10f;
    private Vector3 currentPatrolPoint;
    private bool hasPatrolPoint;

    [Header("Combat Settings")]
    [SerializeField] private float attackCooldown = 1f;
    private bool isOnAttackCooldown;
    [SerializeField] private float forwardShotForce = 10f;
    [SerializeField] private float verticalShotForce = 5f;

    [Header("Detection Ranges")]
    [SerializeField] private float visionRange = 20f;
    [SerializeField] private float engagementRange = 10f;

    private bool isPlayerVisible;
    private bool isPlayerInRange;
    public bool isGrounded;
    public bool isAirborne;
    [SerializeField] private float groundCheckDistance = 2f;
    [SerializeField] private float minAirborneTime = 0.2f;
    private float airborneTimer;

    private void Awake()
    {
        if (playerTransform == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                playerTransform = playerObj.transform;
            }
        }

        if (navAgent == null)
        {
            navAgent = GetComponent<NavMeshAgent>();
        }
    }

    private void Update()
    {
        if (isAirborne)
        {
            airborneTimer += Time.deltaTime;
            Debug.Log($"{name}: airborneTimer={airborneTimer:F2}");

            if (airborneTimer >= minAirborneTime)
            {
                CheckForLanding();
            }
            return;
        }

        DetectPlayer();
        UpdateBehaviourState();   
    }

    private void CheckForLanding()
    {
        isGrounded = Physics.CheckSphere(transform.position, groundCheckDistance, terrainLayer);
        float speed = enemyRb.linearVelocity.magnitude;

        Debug.Log($"{name}: CheckForLanding - isGrounded={isGrounded}, speed={speed:F3}");

        if (isGrounded && speed < 0.1f)
        {
            Debug.Log($"{name}: Landing conditions met, calling DisableAirborne");
            DisableAirborne(); // Re-enable the enemy's AI and NavMeshAgent
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, engagementRange);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, visionRange);
    }

    private void DetectPlayer()
    {
        isPlayerVisible = Physics.CheckSphere(transform.position, visionRange, playerLayerMask);
        isPlayerInRange = Physics.CheckSphere(transform.position, engagementRange, playerLayerMask);
    }

    private void FireProjectile()
    {
        // anim.SetBool("isAttacking", true); // play attack animation if attacking player

        if (projectilePrefab == null || firePoint == null) return;

        Rigidbody projectileRb = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity).GetComponent<Rigidbody>();
        projectileRb.AddForce(transform.forward * forwardShotForce, ForceMode.Impulse);
        projectileRb.AddForce(transform.up * verticalShotForce, ForceMode.Impulse);

        Destroy(projectileRb.gameObject, 3f);
    }

    private void FindPatrolPoint()
    {
        float randomX = Random.Range(-patrolRadius, patrolRadius);
        float randomZ = Random.Range(-patrolRadius, patrolRadius);

        Vector3 potentialPoint = new Vector3(transform.position.x + randomX, transform.position.y, transform.position.z + randomZ);

        if (Physics.Raycast(potentialPoint, -transform.up, 2f, terrainLayer))
        {
            currentPatrolPoint = potentialPoint;
            hasPatrolPoint = true;
        }
    }

    private IEnumerator AttackCooldownRoutine()
    {
        isOnAttackCooldown = true;
        // Stay on last frame of attack animation for the duration of the cooldown
        yield return new WaitForSeconds(attackCooldown);
        isOnAttackCooldown = false;
    }


    private void PerformPatrol()
    {
        anim.SetBool("isAttacking", false); // stop attack animation when patrolling
        
        if (!hasPatrolPoint)
            FindPatrolPoint();

        if (hasPatrolPoint)
            navAgent.SetDestination(currentPatrolPoint);

        if (Vector3.Distance(transform.position, currentPatrolPoint) < 1f)
            hasPatrolPoint = false;
    }

    private void PerformChase()
    {
        anim.SetBool("isAttacking", false); // stop attack animation when chasing

        if (playerTransform != null)
        {
            navAgent.SetDestination(playerTransform.position);
        }
    }

    private static readonly int AttackingHash = Animator.StringToHash("rig|Skeleton_Attack");

    private void PerformAttack()
    {
        anim.SetBool("isAttacking", true);

        navAgent.SetDestination(transform.position);

        if (playerTransform != null)
        {
            Vector3 lookDirection = playerTransform.position - transform.position;
            lookDirection.y = 0f;

            if (lookDirection.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.LookRotation(lookDirection);
            }
        }

        if (!isOnAttackCooldown)
        {
            anim.Play(AttackingHash, 0, 0f);
            FireProjectile();
            StartCoroutine(AttackCooldownRoutine());
        }
    }

    private void UpdateBehaviourState()
    {
        if (!isPlayerVisible && !isPlayerInRange)
        {
            PerformPatrol();
        }
        else if (isPlayerVisible && !isPlayerInRange)
        {
            PerformChase();
        }
        else if (isPlayerVisible && isPlayerInRange)
        {
            PerformAttack();
        }
    }

    public void EnableAirborne()
    {
        isAirborne = true;
        airborneTimer = 0f;

        navAgent.enabled = false;
        enemyRb.useGravity = true; // Allows to use physics for falling
        enemyRb.isKinematic = false;
        enemyRb.linearVelocity = Vector3.zero;

        Debug.Log($"{name}: EnableAirborne called. isAirborne={isAirborne}");
    }

    public void DisableAirborne()
    {
        if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 2f, NavMesh.AllAreas))
        {
            enemyRb.useGravity = false;
            enemyRb.isKinematic = true;
            enemyRb.linearVelocity = Vector3.zero;

            navAgent.enabled = true;
            navAgent.Warp(hit.position);

            isAirborne = false; // only clear the flag on success
        }
        else
        {
            Debug.LogWarning($"{name}: DisableAirborne failed - no NavMesh found within sample distance. Will retry next frame.");
            // isAirborne stays true, so CheckForLanding() keeps trying next frame
        }
    }
}