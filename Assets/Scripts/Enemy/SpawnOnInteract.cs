using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SpawnOnInteract : MonoBehaviour, IInteractable
{
    [Header("Dialogue Settings")]
    public DialogueManager dialogueManager;

    public string npcName = "Villager";

    [TextArea(2, 5)]
    public string[] dialogueLines;

    [Header("Enemy Settings")]
    [Tooltip("Enemy prefab spawned after the dialogue ends.")]
    public GameObject selectedPrefab;

    [Tooltip("Parent Transform for spawned enemies.")]
    public Transform parent;

    [Tooltip("Number of enemies to spawn.")]
    public int numEnemies = 5;

    [Header("Spawn Position")]
    public Transform spawnPoint;

    [Header("Interaction Settings")]
    [SerializeField]
    private string interactionPrompt = "Talk";

    [Tooltip("How long the interactable remains visible after dialogue.")]
    [SerializeField]
    private float disappearDelay = 1f;

    [Header("Spawn Settings")]
    [Tooltip("Time between each spawned enemy.")]
    public float spawnDelay = 0.5f;

    [Tooltip("If enabled, all enemies spawn immediately.")]
    public bool spawnAllAtOnce = false;

    [Header("Other Settings")]
    public bool needCampfire = false;
    public GameObject[] blockedGates;
    public GameObject campfire;

    private bool hasBeenInteractedWith;
    private bool isSpawning;
    private int remainingEnemies;

    private Renderer[] objectRenderers;
    private Collider[] objectColliders;
    private readonly List<GameObject> spawnedEnemies = new List<GameObject>();


    private void Awake()
    {
        if (parent == null)
        {
            parent = transform;
        }

        // Only cache components on this object.
        // Do not include child objects such as gates.
        objectRenderers = GetComponents<Renderer>();
        objectColliders = GetComponents<Collider>();

        DisableGates();
    }

    public string GetPrompt()
    {
        return interactionPrompt;
    }

    public void Interact(GameObject player)
    {
        if (hasBeenInteractedWith || isSpawning)
        {
            return;
        }

        if (dialogueManager == null)
        {
            Debug.LogWarning(
                $"{name}: No DialogueManager has been assigned.",
                this
            );

            return;
        }

        if (selectedPrefab == null)
        {
            Debug.LogWarning(
                $"{name}: No enemy prefab has been assigned.",
                this
            );

            return;
        }

        if (spawnPoint == null)
        {
            Debug.LogWarning(
                $"{name}: No spawn point has been assigned.",
                this
            );

            return;
        }

        if (numEnemies < 0)
        {
            Debug.LogWarning(
                $"{name}: Number of enemies must be greater than zero.",
                this
            );

            return;
        }

        // Prevent repeated interaction while the dialogue is active.
        hasBeenInteractedWith = true;

        // Start the dialogue. Enemy spawning begins in
        // OnDialogueFinished().
        dialogueManager.StartDialogue(
            npcName,
            dialogueLines,
            OnDialogueFinished
        );
    }

    private void OnDialogueFinished()
    {
        if (isSpawning)
        {
            return;
        }

        isSpawning = true;
        remainingEnemies = numEnemies;

        EnableGates();

        StartCoroutine(HideObjectAfterDelay());

        if (spawnAllAtOnce)
        {
            SpawnAllEnemies();
        }
        else
        {
            StartCoroutine(SpawnEnemiesOneByOne());
        }
    }

    private IEnumerator HideObjectAfterDelay()
    {
        yield return new WaitForSeconds(disappearDelay);

        foreach (Renderer objectRenderer in objectRenderers)
        {
            if (objectRenderer != null)
            {
                objectRenderer.enabled = false;
            }
        }

        foreach (Collider objectCollider in objectColliders)
        {
            if (objectCollider != null)
            {
                objectCollider.enabled = false;
            }
        }
    }

    private IEnumerator SpawnEnemiesOneByOne()
    {
        while (remainingEnemies > 0)
        {
            SpawnEnemy();
            remainingEnemies--;

            if (remainingEnemies > 0)
            {
                yield return new WaitForSeconds(spawnDelay);
            }
        }

        isSpawning = false;
        CheckForCompletion();
    }

    private void SpawnAllEnemies()
    {
        while (remainingEnemies > 0)
        {
            SpawnEnemy();
            remainingEnemies--;
        }

        isSpawning = false;
        CheckForCompletion();
    }

    private void SpawnEnemy()
    {
        GameObject enemy = Instantiate(
            selectedPrefab,
            spawnPoint.position,
            spawnPoint.rotation,
            parent
        );

        spawnedEnemies.Add(enemy);
    }

    public void EnableGates()
    {
        if (blockedGates == null)
        {
            return;
        }

        foreach (GameObject gate in blockedGates)
        {
            if (gate != null)
            {
                gate.SetActive(true);
            }
        }
    }

    public void DisableGates()
    {
        if (blockedGates == null)
        {
            return;
        }

        foreach (GameObject gate in blockedGates)
        {
            if (gate != null)
            {
                gate.SetActive(false);
            }
        }
    }

    private void CheckForCompletion()
    {
        if (isSpawning || remainingEnemies > 0)
        {
            return;
        }

        StartCoroutine(WaitForAllEnemiesToDie());
    }

    private IEnumerator WaitForAllEnemiesToDie()
    {
        while (true)
        {
            bool allEnemiesAreDead = true;

            foreach (GameObject enemy in spawnedEnemies)
            {
                if (enemy != null)
                {
                    allEnemiesAreDead = false;
                    break;
                }
            }

            if (allEnemiesAreDead)
            {
                break;
            }

            yield return new WaitForSeconds(0.25f);
        }

        DisableGates();

        if (needCampfire && campfire != null)
        {
            campfire.SetActive(true);
        }
    }
}