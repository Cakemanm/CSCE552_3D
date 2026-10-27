using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Speed")]
    public float walkSpeed = 4f;
    public float sprintSpeed = 6.5f;
    public float airControl = 4f; // how quickly you can steer in the air

    [Header("Jumping")]
    public float jumpHeight = 1.4f;
    public float gravity = -25f;
    public float fallMultiplier = 1.8f; // fall faster than you rise
    public float jumpCutMultiplier = 2.5f; // extra gravity when jump is released early
    public float coyoteTime = 0.12f; // grace period after leaving ledge
    public float jumpBufferTime = 0.12f; // grace period for pressing jump early

    private CharacterController controller;
    private Vector2 moveInput;
    private bool sprintHeld;
    private bool jumpHeld;

    private Vector3 horizontalVelocity;
    private float verticalVelocity;
    private float lastGroundedTime = -999f;
    private float lastJumpPressedTime = -999f;

    public bool IsSprinting { get; private set; }

    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnSprint(InputValue value)
    {
        sprintHeld = value.isPressed;
    }

    private void OnJump(InputValue value)
    {
        jumpHeld = value.isPressed;
        if (jumpHeld)
            lastJumpPressedTime = Time.time;
    }

    void Update()
    {
        bool grounded = controller.isGrounded;
        if (grounded) lastGroundedTime = Time.time;

        // horizontal movement: full control on ground, limited in the air. only sprint if moving forward
        IsSprinting = sprintHeld && moveInput.y > 0f;
        float speed = IsSprinting ? sprintSpeed : walkSpeed;

        Vector3 direction = transform.right * moveInput.x + transform.forward * moveInput.y;
        Vector3 targetVelocity = Vector3.ClampMagnitude(direction, 1f) * speed;

        if (grounded)
            horizontalVelocity = targetVelocity;
        else
            horizontalVelocity = Vector3.Lerp(horizontalVelocity, targetVelocity, airControl * Time.deltaTime);

        // stay snapped to ground
        if (grounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        // jump, if pressed recently (buffer) and grounded recently (coyote time)
        bool jumpBuffered = Time.time - lastJumpPressedTime <= jumpBufferTime;
        bool coyoteOk = Time.time - lastGroundedTime <= coyoteTime;
        if (jumpBuffered && coyoteOk)
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * 2f * -gravity);
            lastJumpPressedTime = -999f; // use up the press
            lastGroundedTime = -999f; // use up the coyote window
        }

        // gravity: normal while rising, stronger while falling or when jump is released early
        float currentGravity = gravity;
        if (verticalVelocity < 0f)
            currentGravity *= fallMultiplier;
        else if (!jumpHeld)
            currentGravity *= jumpCutMultiplier;
        verticalVelocity += currentGravity * Time.deltaTime;

        // move, and stop if hitting a cieling
        CollisionFlags hits = controller.Move((horizontalVelocity + Vector3.up * verticalVelocity) * Time.deltaTime);
        if ((hits & CollisionFlags.Above) != 0 && verticalVelocity > 0f)
            verticalVelocity = 0f;
    }

    void OnDisable()
    {
        IsSprinting = false;
    }
}
