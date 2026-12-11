using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerInteract : MonoBehaviour
{
    [SerializeField] private float range = 3f;
    [SerializeField] private TextMeshProUGUI promptText;

    private Transform cameraTransform;
    private IInteractable current;   // what we're looking at, or null

    private PlayerMenus menus;

    void Awake()
    {
        cameraTransform = GetComponentInChildren<Camera>().transform;
        menus = GetComponent<PlayerMenus>();
    }

    void Update()
    {
        // Don't interact while a menu has the cursor freed
        bool menuOpen = menus.AnyOpen;
        current = menuOpen ? null : FindInteractable();

        promptText.gameObject.SetActive(current != null);
        if (current != null)
            promptText.text = "[E] " + current.GetPrompt();
    }

    IInteractable FindInteractable()
    {
        if (Physics.SphereCast(cameraTransform.position, 0.3f, cameraTransform.forward, out RaycastHit hit, range,
                       Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            //Debug.Log("Looking at: " + hit.collider.name);
            return hit.collider.GetComponentInParent<IInteractable>();
        }

        return null;
    }

    public void OnInteract(InputValue value)
    {
        if (value.isPressed && current != null)
            current.Interact(gameObject);
    }
}