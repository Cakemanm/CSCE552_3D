using UnityEngine;

// Anything the player can use with E: campfires now, doors and NPCs later
public interface IInteractable
{
    string GetPrompt();               // text shown on screen, like "Rest"
    void Interact(GameObject player); // what happens when E is pressed
}