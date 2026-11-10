using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController), typeof(PlayerAbilities))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Speed")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float sprintSpeed = 7.5f;

    [Header("Acceleration")]
    [SerializeField] private float groundAcceleration = 50f;
    [SerializeField] private float airAcceleration = 10f;

    [Header("Jump")]
    [SerializeField] private float jumpHeight = 1.4f;
    [SerializeField] private float doubleJumpHeight = 1.5f;
    [SerializeField] private float gravity = -25f;

    [Header("Dodge")]
    [SerializeField] private float dodgeSpeed = 20f;
    [SerializeField] private float dodgeDuration = 0.18f;
    [SerializeField] private float dodgeCooldown = 0.6f;

    // Sends the dodge direction relative to the player (x = sideways, z = forward)
    public event System.Action<Vector3> Dodged;

    public bool IsSprinting { get; private set; }
    public bool IsGrounded { get; private set; }
    public bool IsDodging => Time.time < dodgeEndTime;

    private CharacterController controller;
    private PlayerStats stats;
    private PlayerAbilities abilities;
    private Health health;

    private Vector3 velocity;

    // Input
    private Vector2 moveInput;
    private bool sprintHeld;
    private bool jumpPressed;
    private bool dodgePressed;

    // Ability state
    private int airJumpsLeft;
    private Vector3 dodgeDirection;
    private float dodgeEndTime;
    private float nextDodgeTime;
    private bool wasDodging;

    //
    private float slowMultiplier = 1f;   // set each frame by things like poison

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        stats = GetComponent<PlayerStats>();
        abilities = GetComponent<PlayerAbilities>();
        health = GetComponent<Health>();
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

    public void OnDodge(InputValue value)
    {
        if (value.isPressed) dodgePressed = true;
    }

    // ---------- Every frame ----------

    void Update()
    {
        IsGrounded = controller.isGrounded;
        if (IsGrounded) airJumpsLeft = 1;

        TryStartDodge();

        bool dodging = IsDodging;
        if (dodging)
        {
            DodgeMovement();
        }
        else
        {
            if (wasDodging) EndDodge();
            MoveHorizontal();
        }
        wasDodging = dodging;

        MoveVertical();

        health.IsInvulnerable = dodging;   // can't be hurt mid-dodge
        controller.Move(velocity * Time.deltaTime);

        // Presses only count for the frame they happened
        jumpPressed = false;
        dodgePressed = false;

        slowMultiplier = 1f;
    }

    // ---------- Walking and sprinting ----------

    void MoveHorizontal()
    {
        IsSprinting = sprintHeld && moveInput.y > 0f;
        float speed = (IsSprinting ? sprintSpeed : walkSpeed) * stats.SpeedMultiplier * slowMultiplier;

        Vector3 direction = transform.right * moveInput.x + transform.forward * moveInput.y;
        Vector3 targetVelocity = Vector3.ClampMagnitude(direction, 1f) * speed;

        float acceleration = IsGrounded ? groundAcceleration : airAcceleration;
        Vector3 horizontal = new Vector3(velocity.x, 0f, velocity.z);
        horizontal = Vector3.MoveTowards(horizontal, targetVelocity, acceleration * Time.deltaTime);

        velocity.x = horizontal.x;
        velocity.z = horizontal.z;
    }

    // ---------- Jumping and double jumping ----------

    void MoveVertical()
    {
        if (IsGrounded && velocity.y < 0f)
            velocity.y = -2f;

        if (jumpPressed)
        {
            if (IsGrounded)
            {
                velocity.y = JumpVelocity(jumpHeight);
            }
            else if (abilities.Has(Ability.DoubleJump) && airJumpsLeft > 0)
            {
                velocity.y = JumpVelocity(doubleJumpHeight);
                airJumpsLeft--;
            }
        }

        velocity.y += gravity * Time.deltaTime;
    }

    float JumpVelocity(float height)
    {
        return Mathf.Sqrt(height * 2f * -gravity);
    }

    // ---------- Dodging ----------

    void TryStartDodge()
    {
        if (!dodgePressed) return;
        if (!abilities.Has(Ability.Dodge) || Time.time < nextDodgeTime) return;

        // Dodge the way you're moving, or hop backward if no keys are held
        Vector3 inputDirection = transform.right * moveInput.x + transform.forward * moveInput.y;
        dodgeDirection = inputDirection.sqrMagnitude > 0.01f ? inputDirection.normalized : -transform.forward;

        dodgeEndTime = Time.time + dodgeDuration;
        nextDodgeTime = Time.time + dodgeCooldown;

        Dodged?.Invoke(transform.InverseTransformDirection(dodgeDirection));
    }

    void DodgeMovement()
    {
        velocity.x = dodgeDirection.x * dodgeSpeed;
        velocity.z = dodgeDirection.z * dodgeSpeed;
    }

    void EndDodge()
    {
        // Drop back to normal speed so you don't drift at dodge speed (especially in the air)
        Vector3 horizontal = new Vector3(velocity.x, 0f, velocity.z);
        horizontal = Vector3.ClampMagnitude(horizontal, sprintSpeed * stats.SpeedMultiplier);
        velocity.x = horizontal.x;
        velocity.z = horizontal.z;
    }

    void OnDisable()
    {
        IsSprinting = false;
    }

    public void StopMoving()
    {
        velocity = Vector3.zero;
    }

    // Called every frame by whatever is slowing us; the strongest slow wins
    public void ApplySlow(float multiplier)
    {
        slowMultiplier = Mathf.Min(slowMultiplier, multiplier);
    }
}