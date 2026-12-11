using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.AI;

public class RandomSpawner : MonoBehaviour
{
    [Header("Enemy Settings")]
    // enemies to be chosen
    public GameObject[] enemies;

    // randomly spawn enemies within specified area
    public Transform parent;

    // spawn number of entities
    public int numEnemies;

    [Header("Spawn Settings")]
    // trigger to spawn enemies
    public Collider spawnEnemies;

    // spawn enemies one by one
    public float spawnDelay = 0.5f;

    // spawn radius for enemies
    public float spawnRadius = 10f;

    // settings for checking valid spawn positions
    [Header("Spawn Check Settings")]
    public LayerMask obstacleLayers;
    public float navMeshSampleDistance = 2f;
    public float spawnCheckRadius = 0.5f;
    public float spawnCheckHeight = 0.5f;
    public int spawnAttempts = 30;

    [Header("Other Settings")]
    // Have the option to spawn enemies individually or spawn them all at once (if in higher quantities) to prevent lag spikes
    public bool instantiateOnStart = false;
    public bool needCampfire = false;
    public GameObject[] blockedGates;
    public GameObject campfire;

    private bool spawningComplete = false;

    void Start()
    {
        if (instantiateOnStart) StartSpawnEnemies();
        DisableGates();
    }

    void Awake()
    {
        if (parent == null) parent = transform;
        if (spawnEnemies == null) {
            spawnEnemies = GetComponent<SphereCollider>();
            if (spawnEnemies == null) {
                spawnEnemies = GetComponent<BoxCollider>();
            } 

            if (spawnEnemies == null) {
                Debug.LogError("No suitable collider found for spawn trigger!");
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            spawnEnemies.enabled = false;
            if (instantiateOnStart) {
                EnableEnemies();
            }
            else
            {
                SpawnEnemies();
            }
            EnableGates();
        }
    }

    public void SpawnEnemies()
    {
        if (numEnemies <= 0 || enemies.Length == 0)
        {
            spawningComplete = true;
            return;
        }

        if (!TryGetSpawnPosition(out Vector3 spawnPosition))
        {
            Debug.LogWarning("Could not find a valid enemy spawn position!");
            numEnemies = 0;
            spawningComplete = true;
            return;
        }

        int randIndex = Random.Range(0, enemies.Length);

        Instantiate(
            enemies[randIndex],
            spawnPosition,
            Quaternion.identity,
            parent
        );

        numEnemies--;

        if (numEnemies > 0)
            StartCoroutine(SpawnDelay());
        else
            spawningComplete = true;
    }

    IEnumerator SpawnDelay()
    {
        yield return new WaitForSeconds(spawnDelay);
        SpawnEnemies();
    }

    public void StartSpawnEnemies()
    {
        Debug.Log(gameObject.name + " Starting to spawn enemies...");
        while (numEnemies > 0 && enemies.Length > 0)
        {
            if (!TryGetSpawnPosition(out Vector3 spawnPosition))
            {
                Debug.LogWarning(gameObject.name + " Could not find a valid enemy spawn position!");
                numEnemies = 0;
                break;
            }

            int randIndex = Random.Range(0, enemies.Length);

            Instantiate(
                enemies[randIndex],
                spawnPosition,
                Quaternion.identity,
                parent
            ).SetActive(false);
            Debug.Log(gameObject.name + " Spawned enemy at " + spawnPosition);
            numEnemies--;
        }
        spawningComplete = true;
        Debug.Log(gameObject.name + " Finished spawning enemies.");
    }

    private bool TryGetSpawnPosition(out Vector3 spawnPosition)
    {
        spawnPosition = Vector3.zero;

        for (int i = 0; i < spawnAttempts; i++)
        {
            Vector2 randomCirclePosition =
                Random.insideUnitCircle * spawnRadius;

            Vector3 randomPosition = new Vector3(
                parent.position.x + randomCirclePosition.x,
                parent.position.y,
                parent.position.z + randomCirclePosition.y
            );

            // Find a nearby position on the NavMesh.
            if (!NavMesh.SamplePosition(
                randomPosition,
                out NavMeshHit hit,
                navMeshSampleDistance,
                NavMesh.AllAreas))
            {
                continue;
            }

            // Check whether the position overlaps an obstacle.
            Vector3 checkPosition = hit.position +
                Vector3.up * spawnCheckHeight;

            if (Physics.CheckSphere(
                checkPosition,
                spawnCheckRadius,
                obstacleLayers,
                QueryTriggerInteraction.Ignore))
            {
                continue;
            }

            spawnPosition = hit.position;
            return true;
        }

        return false;
    }

    public void EnableEnemies()
    {
        Debug.Log("Activating " + parent.childCount + " enemies.");

        for (int i = 0; i < parent.childCount; i++)
        {
            parent.GetChild(i).gameObject.SetActive(true);
        }
    }

    public void EnableGates()
    {
        if (blockedGates == null) return;
        
        for (int i = 0; i < blockedGates.Length; i++)
        {
            blockedGates[i].SetActive(true);
        }
    }

    public void DisableGates()
    {
        if (blockedGates == null) return;

        for (int i = 0; i < blockedGates.Length; i++)
        {
            blockedGates[i].SetActive(false);
        }
    }

    void Update()
    {
        // Debug.Log(
        //     gameObject.name +
        //     " | Spawning Complete: " + spawningComplete +
        //     " | Parent Children: " + parent.childCount +
        //     " | Gates: " + (blockedGates != null ? blockedGates.Length : 0)
        // );

        if (!spawningComplete) return;

        int length = blockedGates != null ? blockedGates.Length : 0;

        if (parent.childCount == length)
        {
            Debug.Log("DESTROYING SPAWNER: " + gameObject.name);

            DisableGates();

            if (needCampfire && campfire != null)
                campfire.SetActive(true);

            Destroy(gameObject);
        }
    }
}
