using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Speed")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float sprintSpeed = 7.5f;

    [Header("Acceleration")]
    [SerializeField] private float groundAcceleration = 50f; // high = snappy on the ground
    [SerializeField] private float airAcceleration = 10f;    // low = momentum carries in the air

    [Header("Jump")]
    [SerializeField] private float jumpHeight = 1.4f;
    [SerializeField] private float gravity = -25f;

    private CharacterController controller;
    private Vector3 velocity;   // current speed in every direction
    private PlayerStats stats;

    // Input, saved by the On... methods and used in Update
    private Vector2 moveInput;
    private bool sprintHeld;
    private bool jumpPressed;

    // Other scripts can read these, but only this script can change them
    public bool IsSprinting { get; private set; }
    public bool IsGrounded { get; private set; }

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        stats = GetComponent<PlayerStats>();
    }

    // ---------- Input ----------

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnSprint(InputValue value)
    {
        sprintHeld = value.isPressed;
    }

    public void OnJump(InputValue value)
    {
        if (value.isPressed) jumpPressed = true;
    }

    // ---------- Every frame ----------

    void Update()
    {
        IsGrounded = controller.isGrounded;

        MoveHorizontal();
        MoveVertical();

        controller.Move(velocity * Time.deltaTime);
    }

    void MoveHorizontal()
    {
        // Only sprint while moving forward
        IsSprinting = sprintHeld && moveInput.y > 0f;
        float speed = (IsSprinting ? sprintSpeed : walkSpeed) * stats.SpeedMultiplier;

        // Turn WASD into a direction based on where the player is facing
        Vector3 direction = transform.right * moveInput.x + transform.forward * moveInput.y;
        Vector3 targetVelocity = Vector3.ClampMagnitude(direction, 1f) * speed;

        // Speed up or slow down toward the target instead of snapping to it
        float acceleration = IsGrounded ? groundAcceleration : airAcceleration;
        Vector3 horizontal = new Vector3(velocity.x, 0f, velocity.z);
        horizontal = Vector3.MoveTowards(horizontal, targetVelocity, acceleration * Time.deltaTime);

        velocity.x = horizontal.x;
        velocity.z = horizontal.z;
    }

    void MoveVertical()
    {
        // A small downward push keeps us snapped to the ground
        if (IsGrounded && velocity.y < 0f)
            velocity.y = -2f;

        if (jumpPressed && IsGrounded)
            velocity.y = Mathf.Sqrt(jumpHeight * 2f * -gravity);
        jumpPressed = false;   // a press only counts for one frame

        velocity.y += gravity * Time.deltaTime;
    }

    void OnDisable()
    {
        IsSprinting = false;
    }
}