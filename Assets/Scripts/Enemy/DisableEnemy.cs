using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class DisableEnemy : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] deathSounds;
    [SerializeField] private HostileAI hostileAI;
    [SerializeField] private SlimeHostileAI slimeHostileAI;
    private Health health;

    void Awake()
    {
        health = GetComponent<Health>();
    }

    void OnEnable()
    {
        health.Died += Disable;
    }

    void OnDisable()
    {
        health.Died -= Disable;
    }

    void Disable()
    {
        DisableCore();

        int randomIndex = Random.Range(0, deathSounds.Length-1);
        // if (deathSounds.Length == 1) randomIndex = 0; // in the event there's only 1 death sound available

        audioSource.PlayOneShot(deathSounds[randomIndex]);

        Destroy(gameObject, deathSounds[randomIndex].length);
    }

    // disable the core functions and appearances of the enemy, but keep the audio source alive to play the death sound
    void DisableCore()
    {
        if (hostileAI != null)
        {
            hostileAI.enabled = false;
        }
        
        if (slimeHostileAI != null)
        {
            slimeHostileAI.enabled = false;
        }

        foreach (Transform child in transform)
        {
            if (child.gameObject.name != audioSource.gameObject.name) child.gameObject.SetActive(false);
        }
    }
}
