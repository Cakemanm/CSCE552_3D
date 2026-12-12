using UnityEngine;

public class DialogueLines : MonoBehaviour, IInteractable
{
    [Header("References")]
    [SerializeField] private DialogueManager dialogueManager;

    [Header("Dialogue Settings")]
    [SerializeField] private string npcName = "Villager";

    [TextArea(2, 5)]
    [SerializeField] private string[] dialogueLines;

    [Header("Optional Second Interact")]
    [SerializeField] private string[] secondLines;

    private bool interact2 = false;

    public string GetPrompt()
    {
        return "Talk";
    }

    public void Interact(GameObject player)
    {
        if (dialogueManager == null)
        {
            Debug.LogError(
                "DialogueManager has not been assigned to DialogueLines.",
                this
            );

            return;
        }

        // If the player has already had the first conversation,
        // start the second conversation.
        if (interact2 &&
            secondLines != null &&
            secondLines.Length > 0)
        {
            Debug.Log("Starting second dialogue.");

            dialogueManager.StartDialogue(
                npcName,
                secondLines
            );

            return;
        }

        // Start the first conversation.
        if (dialogueLines == null || dialogueLines.Length == 0)
        {
            Debug.LogWarning(
                "No first dialogue lines have been assigned.",
                this
            );

            return;
        }

        Debug.Log("Starting first dialogue.");

        dialogueManager.StartDialogue(
            npcName,
            dialogueLines,
            dialogueManager.LoadSceneAfterDialogue
        );

        interact2 = true;
    }
}