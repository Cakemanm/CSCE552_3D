using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class SlimeHostileAI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private NavMeshAgent navAgent;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Rigidbody enemyRb;

    [Header("Layers")]
    [SerializeField] private LayerMask terrainLayer;
    [SerializeField] private LayerMask playerLayerMask;

    [Header("Patrol Settings")]
    [SerializeField] private float patrolRadius = 10f;
    private Vector3 currentPatrolPoint;
    private bool hasPatrolPoint;

    [Header("Detection Ranges")]
    [SerializeField] private float visionRange = 20f;
    [SerializeField] private float engagementRange = 10f;

    [Header("Jump Settings")]
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private float jumpForwardForce = 5f;
    [SerializeField] private float jumpCooldown = 1f;
    [SerializeField] private float jumpDistance = 15f;
    private bool canJump = true;

    private bool isPlayerVisible;
    private bool isPlayerInRange;
    public bool isGrounded;
    public bool isAirborne;
    [SerializeField] private float groundCheckDistance = 0.3f;
    [SerializeField] private float groundCheckOffset = 0.5f;
    [SerializeField] private float minAirborneTime = 0.2f;
    private float airborneTimer;

    private float test = 0f;

    private void Awake()
    {
        if (playerTransform == null)
        {
            GameObject playerObj = GameObject.Find("Player");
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
        Vector3 checkPosition = transform.position + Vector3.down * groundCheckOffset;
        
        isGrounded = Physics.CheckSphere(checkPosition, groundCheckDistance, terrainLayer);
        float speed = enemyRb.linearVelocity.magnitude;

        Debug.Log($"{name}: CheckForLanding - isGrounded={isGrounded}, speed={speed:F3}");

        if (isGrounded && enemyRb.linearVelocity.y <= 0f)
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

    private void PerformPatrol()
    {
        if (!hasPatrolPoint)
            FindPatrolPoint();

        if (hasPatrolPoint)
            navAgent.SetDestination(currentPatrolPoint);

        if (Vector3.Distance(transform.position, currentPatrolPoint) < 1f)
            hasPatrolPoint = false;
    }

    private void PerformChase()
    {
        if (playerTransform == null)
            return;
        
        float distance = Vector3.Distance(transform.position, playerTransform.position);

        if (distance <= jumpDistance)
        {
            JumpTowardPlayer();
        }
    }

    private void UpdateBehaviourState()
    {
        if (!isPlayerVisible && !isPlayerInRange)
        {
            PerformPatrol();
        }
        else if ((isPlayerVisible && !isPlayerInRange) || (isPlayerVisible && isPlayerInRange))
        {
            PerformChase();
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

    private void JumpTowardPlayer()
    {
        if (!canJump || playerTransform == null)
            return;
        
        Vector3 direction = playerTransform.position - transform.position;
        direction.y = 0f;
        direction.Normalize();

        // Face the player before jumping
        transform.rotation = Quaternion.LookRotation(direction);

        // Disable the NavMeshAgent while airborne
        EnableAirborne();

        Vector3 jumpVelocity = direction * jumpForwardForce;
        jumpVelocity.y = jumpForce;
        enemyRb.AddForce(jumpVelocity, ForceMode.VelocityChange);

        canJump = false;
        StartCoroutine(JumpCooldown());
    }

    IEnumerator JumpCooldown()
    {
        yield return new WaitForSeconds(jumpCooldown);
        canJump = true;
    }
}