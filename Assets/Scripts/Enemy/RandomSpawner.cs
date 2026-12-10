using UnityEngine;
using System.Collections;
using System.Collections.Generic;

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

    [Header("Other Settings")]
    // Have the option to spawn enemies individually or spawn them all at once (if in higher quantities) to prevent lag spikes
    public bool instantiateOnStart = false;
    public bool needCampfire = false;
    public GameObject[] blockedGates;
    public GameObject campfire;

    void Start()
    {
        if (instantiateOnStart) StartSpawnEnemies();
        DisableGates();
    }

    void Awake()
    {
        if (parent == null) parent = transform;
        if (spawnEnemies == null) spawnEnemies = GetComponent<SphereCollider>();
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
        if (numEnemies <= 0) return;
        else
        {
            int randIndex = Random.Range(0, enemies.Length);

            Vector2 randomCirclePosition = Random.insideUnitCircle * spawnRadius;

            Vector3 randomSpawnPosition = new Vector3(
                parent.position.x + randomCirclePosition.x,
                parent.position.y,
                parent.position.z + randomCirclePosition.y
            );
            
            Instantiate(enemies[randIndex], randomSpawnPosition, Quaternion.identity, parent);
            StartCoroutine(SpawnDelay());
        }
    }

    IEnumerator SpawnDelay()
    {
        yield return new WaitForSeconds(spawnDelay);
        numEnemies--;
        SpawnEnemies();
    }

    public void StartSpawnEnemies()
    {
        if (numEnemies <= 0) return;
        else
        {
            int randIndex = Random.Range(0, enemies.Length);

            Vector2 randomCirclePosition = Random.insideUnitCircle * spawnRadius;

            Vector3 randomSpawnPosition = new Vector3(
                parent.position.x + randomCirclePosition.x,
                parent.position.y,
                parent.position.z + randomCirclePosition.y
            );

            Instantiate(enemies[randIndex], randomSpawnPosition, Quaternion.identity, parent).SetActive(false);

            numEnemies--;
            StartSpawnEnemies();
        }
    }

    public void EnableEnemies()
    {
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
        int length = blockedGates != null ? blockedGates.Length : 0;
        
        if (parent.childCount <= length)
        {
            DisableGates();
            if (needCampfire)
            {
                // Logic to enable campfire or related behavior
                if (campfire != null) campfire.SetActive(true);
            }
            Destroy(gameObject);
        }
    }
}
