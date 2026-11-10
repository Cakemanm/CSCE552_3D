using UnityEngine;

public class Campfire : MonoBehaviour, IInteractable
{
    [SerializeField] private string displayName = "Campfire";
    [SerializeField] private GameObject fireVisual;   // flames and light, shown once lit
    [SerializeField] private Transform spawnPoint;    // where the player appears

    public string DisplayName => displayName;
    public Transform SpawnPoint => spawnPoint;
    public bool IsLit { get; private set; }

    void Start()
    {
        fireVisual.SetActive(false);
    }

    public string GetPrompt()
    {
        return IsLit ? "Rest" : "Light campfire";
    }

    public void Interact(GameObject player)
    {
        PlayerRespawn respawn = player.GetComponent<PlayerRespawn>();

        if (!IsLit)
        {
            LightFire(respawn);
        }
        else
        {
            respawn.RestAt(this);
            player.GetComponent<RestMenu>().Open(this);
        }
    }

    void LightFire(PlayerRespawn respawn)
    {
        IsLit = true;
        fireVisual.SetActive(true);
        respawn.Unlock(this);   // adds it to the travel list and sets it as the spawn point
        Debug.Log("Lit " + displayName);
    }
}