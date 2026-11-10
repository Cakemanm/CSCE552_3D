using UnityEngine;

public class CameraEffects : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;

    [Header("Sprint FOV")]
    [SerializeField] private float normalFOV = 60f;
    [SerializeField] private float sprintFOV = 68f;
    [SerializeField] private float fovSpeed = 8f;

    [Header("Dodge")]
    [SerializeField] private float dodgeFOVKick = 6f;    // brief widen of the view
    [SerializeField] private float dodgeTilt = 4f;       // degrees of lean toward the dodge
    [SerializeField] private float dodgeDip = 0.08f;     // camera lowers slightly
    [SerializeField] private float recoverSpeed = 8f;    // how fast the effects settle

    private PlayerMovement movement;
    private PlayerLook look;

    private Vector3 startPosition;
    private float currentFOV;
    private float fovKick;
    private float tilt;
    private float dip;

    void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        look = GetComponent<PlayerLook>();
        if (playerCamera == null) playerCamera = GetComponentInChildren<Camera>();

        startPosition = playerCamera.transform.localPosition;
        currentFOV = normalFOV;
    }

    void OnEnable()
    {
        movement.Dodged += OnDodged;
    }

    void OnDisable()
    {
        movement.Dodged -= OnDodged;
    }

    void OnDodged(Vector3 localDirection)
    {
        fovKick = dodgeFOVKick;
        tilt = -localDirection.x * dodgeTilt;   // dodge right = lean right
        dip = dodgeDip;
    }

    // LateUpdate runs after every Update, so these effects go on top of PlayerLook
    void LateUpdate()
    {
        float dt = Time.deltaTime;

        // Ease every effect back toward zero
        fovKick = Mathf.Lerp(fovKick, 0f, recoverSpeed * dt);
        tilt = Mathf.Lerp(tilt, 0f, recoverSpeed * dt);
        dip = Mathf.Lerp(dip, 0f, recoverSpeed * dt);

        // Sprint changes the base FOV; the dodge kick adds on top
        float targetFOV = movement.IsSprinting ? sprintFOV : normalFOV;
        currentFOV = Mathf.Lerp(currentFOV, targetFOV, fovSpeed * dt);
        playerCamera.fieldOfView = currentFOV + fovKick;

        // Final camera position and rotation
        playerCamera.transform.localPosition = startPosition + Vector3.down * dip;
        playerCamera.transform.localRotation = Quaternion.Euler(look.Pitch, 0f, tilt);
    }
}