using System.Collections.Generic;
using UnityEngine;

// Put on an enemy (or a breakable pot) to spawn pickups when it dies
[RequireComponent(typeof(Health))]
public class DropOnDeath : MonoBehaviour
{
    [System.Serializable]
    public class Drop
    {
        public GameObject prefab;                // a Pickup prefab
        [Range(0f, 1f)] public float chance = 1f; // 1 = always, 0.25 = 25% of the time
        public int count = 1;
    }

    [SerializeField] private List<Drop> drops = new List<Drop>();
    [SerializeField] private float scatter = 0.75f;   // how far apart drops land

    private Health health;

    void Awake()
    {
        health = GetComponent<Health>();
    }

    void OnEnable()
    {
        health.Died += SpawnDrops;
    }

    void OnDisable()
    {
        health.Died -= SpawnDrops;
    }

    void SpawnDrops()
    {
        foreach (Drop drop in drops)
        {
            if (Random.value > drop.chance) continue;   // failed the roll

            for (int i = 0; i < drop.count; i++)
            {
                Vector2 offset = Random.insideUnitCircle * scatter;
                Vector3 position = transform.position + new Vector3(offset.x, 0f, offset.y);
                Instantiate(drop.prefab, position, Quaternion.identity);
            }
        }
    }
}
