using UnityEngine;

/// <summary>
/// Handles the player's movement, jump and AC jetpack.
/// Tap Jump on the ground to jump, press and hold it again in the air to thrust.
/// </summary>
[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerTemperature))]
public class PlayerMovement : MonoBehaviour, IGravityAffected
{
    [Header("Movement")]
    [SerializeField, Tooltip("Maximum horizontal movement speed.")]
    private float _Speed = 5f;
    [SerializeField, Tooltip("Deceleration applied when there is no movement input.")]
    private float _Friction = 40f;
    [SerializeField, Tooltip("Acceleration applied while movement input is held.")]
    private float _Acceleration = 30f;
    [SerializeField, Tooltip("How fast the player turns towards its movement direction, in degrees per second.")]
    private float _TurnSpeed = 720f;

    [Header("Jump")]
    [SerializeField, Tooltip("Height reached by a regular jump.")]
    private float _JumpHeight = 2.5f;
    [SerializeField, Tooltip("Gravity multiplier applied while falling.")]
    private float _FallGravityMultiplier = 2.2f;
    [SerializeField, Tooltip("Multiplier applied to upward velocity when the jump button is released early.")]
    private float _JumpCutMultiplier = 0.5f;
    [SerializeField, Tooltip("Time window during which a jump can still be performed after leaving the ground.")]
    private float _CoyoteTime = 0.12f;
    [SerializeField, Tooltip("Time during which a jump input is buffered before landing.")]
    private float _JumpBufferTime = 0.12f;

    [Header("Jetpack")]
    [SerializeField, Tooltip("Time the thrust takes to build up. Higher is softer.")]
    private float _ThrustSmoothTime = 0.25f;
    [SerializeField, Tooltip("Gravity multiplier while falling after a thrust, until landing. Lower is softer.")]
    private float _ThrustFallMultiplier = 0.6f;
    [SerializeField, Tooltip("Maximum upward speed the jetpack can reach.")]
    private float _MaxThrustSpeed = 5.5f;
    [SerializeField, Tooltip("Heat added per second while thrusting.")]
    private float _ThrustHeatRate = 60f;

    [Header("Audio")]
    [SerializeField] private AudioSource _AudioSource;
    [SerializeField] private AudioClip _JumpClip;

    private InputSystem_Actions _Control;
    private CharacterController _CharacterController;
    private PlayerTemperature _Temperature;
    private Transform _CameraTransform;

    private Vector3 _Velocity;
    private float _CoyoteTimer;
    private float _JumpBufferTimer;
    private bool _IsJumping;
    private bool _ThrustRequested;
    private float _ThrustVelocity;
    private bool _HasThrusted;

    public float VerticalVelocity { get; set; }
    public bool IsGrounded => _CharacterController.isGrounded;
    public bool IsThrusting { get; private set; }

    /// <summary>
    /// Velocity added by the wind area the player is in.
    /// </summary>
    public Vector3 Wind { get; set; }

    /// <summary>
    /// Camera transform, resolved lazily because the camera may not exist yet during Awake.
    /// </summary>
    private Transform CameraTransform
    {
        get
        {
            if (_CameraTransform == null)
            {
                Camera cam = Camera.main;
                if (cam == null) cam = FindFirstObjectByType<Camera>();
                if (cam != null) _CameraTransform = cam.transform;
            }
            return _CameraTransform;
        }
    }

    private void Awake()
    {
        _Control = new InputSystem_Actions();
        _CharacterController = GetComponent<CharacterController>();
        _Temperature = GetComponent<PlayerTemperature>();

        if (_AudioSource == null) _AudioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        _Control.Player.Enable();
    }

    private void OnDisable()
    {
        _Control.Player.Disable();
        IsThrusting = false;
        _ThrustRequested = false;
    }

    private void OnDestroy()
    {
        _Control.Dispose();
    }

    private void Update()
    {
        // Ignores the inputs while a menu is open.
        if (Time.timeScale == 0f)
        {
            _ThrustRequested = false;
            return;
        }

        UpdateTimers();
        HandleJumpInput();
        UpdateThrust();
        UpdateVerticalVelocity();
        UpdateHorizontalVelocity();
        RotateTowardsMovement();
        MovePlayer();
    }

    /// <summary>
    /// Updates the timers used for coyote time and jump buffering.
    /// </summary>
    private void UpdateTimers()
    {
        if (IsGrounded)
        {
            _CoyoteTimer = _CoyoteTime;
            _IsJumping = false;
            _HasThrusted = false;
        }
        else
        {
            _CoyoteTimer -= Time.deltaTime;
        }

        _JumpBufferTimer -= Time.deltaTime;
    }

    /// <summary>
    /// Jumps when possible. A press made in the air requests the jetpack instead.
    /// </summary>
    private void HandleJumpInput()
    {
        if (_Control.Player.Jump.WasPressedThisFrame())
        {
            _JumpBufferTimer = _JumpBufferTime;
            _ThrustRequested = _CoyoteTimer <= 0f;
        }

        if (_JumpBufferTimer > 0f && _CoyoteTimer > 0f)
        {
            _ThrustRequested = false;
            _IsJumping = true;
            LaunchJump(_JumpHeight);
        }

        if (_Control.Player.Jump.WasReleasedThisFrame())
        {
            _ThrustRequested = false;

            if (_IsJumping && VerticalVelocity > 0f) VerticalVelocity *= _JumpCutMultiplier;
            _IsJumping = false;
        }
    }

    /// <summary>
    /// Runs the jetpack while Jump is held in the air and the AC is not overheated.
    /// </summary>
    private void UpdateThrust()
    {
        IsThrusting = _ThrustRequested && !IsGrounded && !_Temperature.IsOverheated;
        if (!IsThrusting) return;

        _IsJumping = false;
        _Temperature.AddHeat(_ThrustHeatRate * Time.deltaTime);
    }

    /// <summary>
    /// Eases towards the thrust speed while the jetpack runs, applies gravity otherwise.
    /// </summary>
    private void UpdateVerticalVelocity()
    {
        if (IsThrusting)
        {
            _HasThrusted = true;
            VerticalVelocity = Mathf.SmoothDamp(VerticalVelocity, _MaxThrustSpeed, ref _ThrustVelocity, _ThrustSmoothTime);
            return;
        }

        _ThrustVelocity = 0f;

        // Falls slower between two thrusts, so that the next one doesn't have to catch a fast fall.
        float fallMultiplier = _HasThrusted ? _ThrustFallMultiplier : _FallGravityMultiplier;
        PhMotor.ApplyGravity(this, Time.deltaTime, VerticalVelocity < 0f ? fallMultiplier : 1f);
    }

    /// <summary>
    /// Smoothly moves the horizontal velocity towards the requested one.
    /// </summary>
    private void UpdateHorizontalVelocity()
    {
        Vector3 direction = GetMoveDirection();
        bool hasInput = direction.sqrMagnitude > 0.0001f;

        float rate = hasInput ? _Acceleration : _Friction;
        _Velocity = Vector3.MoveTowards(_Velocity, direction * _Speed, rate * Time.deltaTime);
    }

    /// <summary>
    /// Turns the player towards its horizontal movement direction.
    /// </summary>
    private void RotateTowardsMovement()
    {
        if (_Velocity.sqrMagnitude <= 0.5f) return;

        Quaternion targetRotation = Quaternion.LookRotation(_Velocity);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, _TurnSpeed * Time.deltaTime);
    }

    /// <summary>
    /// Converts the movement input into a world direction relative to the camera.
    /// </summary>
    private Vector3 GetMoveDirection()
    {
        Vector2 input = _Control.Player.Move.ReadValue<Vector2>();
        Vector3 direction = new Vector3(input.x, 0f, input.y);

        Transform cam = CameraTransform;
        if (cam != null)
        {
            Vector3 cameraForward = cam.forward;
            cameraForward.y = 0f;
            cameraForward.Normalize();

            Vector3 cameraRight = cam.right;
            cameraRight.y = 0f;
            cameraRight.Normalize();

            direction = cameraRight * input.x + cameraForward * input.y;
        }

        return Vector3.ClampMagnitude(direction, 1f);
    }

    /// <summary>
    /// Applies horizontal and vertical movement through the CharacterController.
    /// </summary>
    private void MovePlayer()
    {
        Vector3 motion = _Velocity + Wind + Vector3.up * VerticalVelocity;
        CollisionFlags hits = _CharacterController.Move(motion * Time.deltaTime);

        // Without this the player would stay glued under furniture until gravity catches up.
        if ((hits & CollisionFlags.Above) != 0 && VerticalVelocity > 0f) VerticalVelocity = 0f;
    }

    /// <summary>
    /// Launches a jump using the velocity required for the requested height.
    /// </summary>
    private void LaunchJump(float height)
    {
        VerticalVelocity = PhMotor.GetJumpVelocity(height);
        _JumpBufferTimer = 0f;
        _CoyoteTimer = 0f;

        if (_AudioSource != null && _JumpClip != null) _AudioSource.PlayOneShot(_JumpClip);
    }

    /// <summary>
    /// Launches the player vertically, for example from a bouncy object.
    /// </summary>
    public void Bounce(float bounceHeight)
    {
        _IsJumping = false;
        LaunchJump(bounceHeight);
    }

    /// <summary>
    /// Moves the player instantly and cancels its momentum. Use this instead of setting
    /// transform.position, which the CharacterController can overwrite.
    /// </summary>
    public void Teleport(Vector3 position)
    {
        _CharacterController.enabled = false;
        transform.position = position;
        _CharacterController.enabled = true;

        _Velocity = Vector3.zero;
        Wind = Vector3.zero;
        VerticalVelocity = 0f;
        _CoyoteTimer = 0f;
        _JumpBufferTimer = 0f;
        _IsJumping = false;
        _ThrustRequested = false;
        _HasThrusted = false;
        IsThrusting = false;
    }
}
