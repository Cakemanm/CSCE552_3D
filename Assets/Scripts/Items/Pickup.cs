using UnityEngine;

// Any collectible item. Add one or more PickupEffect scripts to the same object to decide what it does.
[RequireComponent(typeof(Collider))]
public class Pickup : MonoBehaviour
{
    [Header("Motion")]
    [SerializeField] private float spinSpeed = 90f;    // degrees per second
    [SerializeField] private float bobHeight = 0.15f;  // how far it floats up and down
    [SerializeField] private float bobSpeed = 2f;

    [Header("Feedback")]
    [SerializeField] private AudioClip pickupSound;    // optional

    private PickupEffect[] effects;
    private Vector3 startPosition;

    void Awake()
    {
        effects = GetComponents<PickupEffect>();   // every effect on this object
        GetComponent<Collider>().isTrigger = true;  // walk through it, don't bump into it
    }

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        transform.Rotate(Vector3.up * spinSpeed * Time.deltaTime, Space.World);
        transform.position = startPosition + Vector3.up * Mathf.Sin(Time.time * bobSpeed) * bobHeight;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        bool used = false;
        foreach (PickupEffect effect in effects)
        {
            if (effect.Apply(other.gameObject))
                used = true;
        }

        if (!used) return;   // e.g. a health item at full HP stays on the ground

        if (pickupSound != null)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position);

        Destroy(gameObject);
    }
}
