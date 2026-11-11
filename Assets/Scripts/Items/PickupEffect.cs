using UnityEngine;

// The base for everything a pickup can do. "abstract" means it can't be used by itself:
// each effect (give IP, give coins, heal...) is a separate script that fills in Apply.
public abstract class PickupEffect : MonoBehaviour
{
    // Return true if the effect did something, so the pickup gets used up
    public abstract bool Apply(GameObject player);
}
