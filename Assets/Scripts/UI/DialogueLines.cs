using UnityEngine;

public class DialogueLines : MonoBehaviour, IInteractable
{
    public DialogueManager dialogueManager;
    public string npcName = "Villager";
    
    [TextArea(2, 5)]
    public string[] dialogueLines;
    private bool interact2 = false;
    [Header("Optional Second Interact")]
    public string[] secondLines;

    public string GetPrompt()
    {
        return "Talk";
    }

    public void Interact(GameObject player)
    {
        if (interact2 == true && secondLines.Length > 0)
        {
            Debug.Log("Second Dialogue");
            dialogueManager.StartDialogue(npcName, secondLines);
            return;
        }
        dialogueManager.StartDialogue(npcName, dialogueLines);
        interact2 = true;
    }
}