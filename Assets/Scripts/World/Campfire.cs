using UnityEngine;

public class Campfire : MonoBehaviour, IInteractable
{
    [Header("Identity")]
    [SerializeField] private string id;                       // must be unique; save files use it. Empty = use the display name
    [SerializeField] private string displayName = "Campfire";

    [Header("Visuals")]
    [SerializeField] private GameObject fireVisual;           // flames and light, shown once lit
    [SerializeField] private GameObject unlitVisual;          // optional: shown only while unlit

    [Header("Spawning")]
    [SerializeField] private Transform spawnPoint;            // where the player appears

    public string Id => string.IsNullOrEmpty(id) ? displayName : id;
    public string DisplayName => displayName;
    public Transform SpawnPoint => spawnPoint;
    public bool IsLit { get; private set; }

    void Start()
    {
        UpdateVisuals();   // IsLit may already be true if a save was loaded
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
            SetLit();
            respawn.Unlock(this);   // adds it to the travel list and sets it as the spawn point
            Debug.Log("Lit " + displayName);
        }
        else
        {
            respawn.RestAt(this);
            player.GetComponent<RestMenu>().Open(this);
        }
    }

    // Lights the fire without any other effects (also used when loading a save)
    public void SetLit()
    {
        IsLit = true;
        UpdateVisuals();
    }

    void UpdateVisuals()
    {
        fireVisual.SetActive(IsLit);
        if (unlitVisual != null)
            unlitVisual.SetActive(!IsLit);
    }
}
