using System.Collections.Generic;
using UnityEngine;

// Add new abilities to the END of this list (Unity saves enums as numbers)
public enum Ability { DoubleJump, Dodge, PoisonResistance, FireResistance }

public class PlayerAbilities : MonoBehaviour
{
    // Visible in the Inspector, so you can add or remove abilities live while testing
    [SerializeField] private List<Ability> unlocked = new List<Ability>();

    public event System.Action<Ability> Unlocked;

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
}