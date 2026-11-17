using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class RandomSpawner : MonoBehaviour
{
    // enemies to be chosen
    public GameObject[] enemies;

    // randomly spawn enemies within specified area
    public Transform parent;

    // spawn number of entities
    public int numEnemies;

    // trigger to spawn enemies
    public Collider spawnEnemies;

    // spawn enemies one by one
    public float spawnDelay = 0.5f;

    // spawn radius for enemies
    public float spawnRadius = 10f;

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
            SpawnEnemies();
        }
    }

    public void SpawnEnemies()
    {
        if (numEnemies <= 0) return;
        else
        {
            int randIndex = Random.Range(0, enemies.Length);
            Vector3 randomSpawnPosition = parent.position + Random.insideUnitSphere * spawnRadius;
            randomSpawnPosition.y = 3;
            Instantiate(enemies[randIndex], randomSpawnPosition, Quaternion.identity);
            StartCoroutine(SpawnDelay());
        }
    }

    IEnumerator SpawnDelay()
    {
        yield return new WaitForSeconds(spawnDelay);
        numEnemies--;
        SpawnEnemies();
    }
}
