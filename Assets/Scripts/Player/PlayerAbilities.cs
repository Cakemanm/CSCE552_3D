using System.Collections.Generic;
using UnityEngine;

// Add new abilities to the END of this list (Unity and save files store enums as numbers)
public enum Ability { DoubleJump, Dodge, PoisonResistance, FireResistance, Firebolt }

public class PlayerAbilities : MonoBehaviour
{
    // Visible in the Inspector, so you can add or remove abilities live while testing
    [SerializeField] private List<Ability> unlocked = new List<Ability>();

    public event System.Action<Ability> Unlocked;

    // Read-only view of the list, for the character sheet and saving
    public IReadOnlyList<Ability> UnlockedAbilities => unlocked;

    public bool Has(Ability ability)
    {
        return unlocked.Contains(ability);
    }

    public void Unlock(Ability ability)
    {
        if (unlocked.Contains(ability)) return;   // already have it

        unlocked.Add(ability);
        Debug.Log("Unlocked " + ability);
        Unlocked?.Invoke(ability);
    }

    public void Lock(Ability ability)
    {
        unlocked.Remove(ability);
    }

    // Replaces the whole list (used when loading a save)
    public void SetAll(List<Ability> abilities)
    {
        unlocked = new List<Ability>(abilities);
    }
}
