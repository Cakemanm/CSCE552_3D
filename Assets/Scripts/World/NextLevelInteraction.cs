using UnityEngine;
using UnityEngine.SceneManagement;

public class NextLevelInteraction : MonoBehaviour, IInteractable
{
    [Header("Identity")]
    [SerializeField] private string id;                       // must be unique; save files use it. Empty = use the display name
    [SerializeField] private string displayName = "Dungeon";
    [SerializeField] private string prompt = "Leave the Dungeon?";

    [Header("Next Level")]
    [SerializeField] private string nextLevelSceneName;       // the name of the scene to load when interacting

    public string Id => string.IsNullOrEmpty(id) ? displayName : id;
    public string DisplayName => displayName;

    public string GetPrompt()
    {
        return prompt;
    }

    public void Interact(GameObject player)
    {
        if (!string.IsNullOrEmpty(nextLevelSceneName))
        {
            SceneManager.LoadScene(nextLevelSceneName);
        }
    }
}
