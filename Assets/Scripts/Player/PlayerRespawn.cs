using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Health), typeof(PlayerStats), typeof(PlayerMovement))]
public class PlayerRespawn : MonoBehaviour
{
    [SerializeField] private float respawnDelay = 2f;

    public Campfire CurrentSpawn { get; private set; }

    // Other scripts can read the list, but only this script can add to it
    public IReadOnlyList<Campfire> UnlockedCampfires => unlocked;

    // Announced every time the player rests (enemies will respawn on this later)
    public event System.Action Rested;

    private List<Campfire> unlocked = new List<Campfire>();

    private Health health;
    private PlayerStats stats;
    private PlayerMovement movement;
    private CharacterController controller;

    private Vector3 startPosition;   // used if no campfire has been lit yet
    private Quaternion startRotation;

    void Awake()
    {
        health = GetComponent<Health>();
        stats = GetComponent<PlayerStats>();
        movement = GetComponent<PlayerMovement>();
        controller = GetComponent<CharacterController>();

        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    void OnEnable()
    {
        health.Died += OnDied;
    }

    void OnDisable()
    {
        health.Died -= OnDied;
    }

    // ---------- Campfires ----------

    public void Unlock(Campfire fire)
    {
        if (!unlocked.Contains(fire))
            unlocked.Add(fire);

        CurrentSpawn = fire;
    }

    public void RestAt(Campfire fire)
    {
        CurrentSpawn = fire;
        RestoreVitals();
        Rested?.Invoke();
    }

    public void TeleportTo(Campfire fire)
    {
        CurrentSpawn = fire;
        MoveTo(fire.SpawnPoint.position, fire.SpawnPoint.rotation);
    }

    void RestoreVitals()
    {
        health.ResetHealth();
        stats.RestoreActionPoints(stats.MaxActionPoints);
    }

    // ---------- Death ----------

    void OnDied()
    {
        movement.enabled = false;
        Invoke(nameof(Respawn), respawnDelay);
    }

    void Respawn()
    {
        if (CurrentSpawn != null)
            MoveTo(CurrentSpawn.SpawnPoint.position, CurrentSpawn.SpawnPoint.rotation);
        else
            MoveTo(startPosition, startRotation);

        RestoreVitals();
        movement.enabled = true;
    }

    // ---------- Moving the player ----------

    void MoveTo(Vector3 position, Quaternion rotation)
    {
        // A Character Controller ignores position changes while it's enabled
        controller.enabled = false;
        transform.SetPositionAndRotation(position, rotation);
        controller.enabled = true;

        movement.StopMoving();   // don't arrive still carrying fall speed
    }
}