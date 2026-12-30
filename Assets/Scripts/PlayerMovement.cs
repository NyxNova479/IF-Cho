using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Handles the player's movement, jumping, wall jumping and audio feedback.
/// </summary>
public class PlayerMovement : MonoBehaviour, IGravityAffected
{
    /// <summary>
    /// Represents the current state of the jump input.
    /// </summary>
    private enum JumpInputState
    {
        Idle,
        PendingTap,
        Charging
    }

    [Header("Input")]
    [SerializeField, Tooltip("Input actions used to control the player.")]
    private InputSystem_Actions _Control;

    #region Camera
    [Header("Camera")]
    [SerializeField] private float _TurnSpeed = 720f;
    private Transform _CameraTransform;

    public bool IsCharging => _JumpState == JumpInputState.Charging;
    public bool IsCatapulting => _IsCatapulting;
    #endregion

    #region Mouvement
    private CharacterController _CharactereController;
    private Vector3 _Velocity;
    private Vector3 _Dir;

    [Header("Movement")]
    [SerializeField, Tooltip("Maximum horizontal movement speed.")]
    private float _Speed;
    [SerializeField, Tooltip("Deceleration applied when there is no movement input.")]
    private float _Friction;
    [SerializeField, Tooltip("Acceleration applied while movement input is held.")]
    private float _Acceleration; 
    #endregion

    #region Jump
    [Header("Jump")]
    [SerializeField, Tooltip("Height reached by a regular jump.")]
    private float _JumpHeight = 2.5f;
    [SerializeField, Tooltip("Height reached by an air jump.")]
    private float _DoubleJumpHeight = 2f;
    [SerializeField, Tooltip("Maximum number of air jumps available after leaving the ground.")]
    private int _MaxAirJumps = 1;
    [SerializeField, Tooltip("Gravity multiplier applied while falling.")]
    private float _FallGravityMultiplier = 2.2f;
    [SerializeField, Tooltip("Multiplier applied to upward velocity when the jump button is released early.")]
    private float _JumpCutMultiplier = 0.5f;
    [SerializeField, Tooltip("Time window during which a jump can still be performed after leaving the ground.")]
    private float _CoyoteTime = 0.12f;
    [SerializeField, Tooltip("Time during which a jump input is buffered before landing.")]
    private float _JumpBufferTime = 0.12f;
    private int _AirJumpsRemaining;
    private float _CoyoteTimer;
    private float _JumpBufferTimer; 
    #endregion

    #region Wall Jump
    [Header("Wall Jump")]
    [SerializeField, Tooltip("Height reached by a wall jump.")]
    private float _WallJumpHeight = 2.5f;
    [SerializeField, Tooltip("Force applied away from the wall during a wall jump.")]
    private float _WallJumpPushForce = 8f;
    [SerializeField, Tooltip("Time window during which a wall jump remains available after contact.")]
    private float _WallCoyoteTime = 0.15f;
    [SerializeField, Tooltip("Duration during which horizontal movement is locked after a wall jump.")]
    private float _WallJumpLockTime = 0.15f;
    [SerializeField, Tooltip("Maximum downward speed while sliding along a wall.")]
    private float _WallSlideMaxSpeed = 3f;
    [SerializeField, Tooltip("Duration for which the player sticks to a wall before sliding.")]
    private float _WallStickTime = 0.2f;
    [SerializeField, Tooltip("Layers that can be used for wall jumping.")]
    private LayerMask _WallLayer = ~0;
    private Vector3 _WallNormal;
    private float _WallCoyoteTimer;
    private float _WallJumpLockTimer;
    private float _WallStickTimer;
    private bool _HasUsedWallStick; 
    #endregion

    #region Charged Jump
    [Header("Charged Jump")]
    [SerializeField, Tooltip("Maximum height reached by a fully charged jump.")]
    private float _ChargedJumpMaxHeight = 5f;
    [SerializeField, Tooltip("Minimum hold duration required to start charging a jump.")]
    private float _HoldThreshold = 0.12f;
    [SerializeField, Tooltip("Time required to fully charge a jump.")]
    private float _ChargeDuration = 0.8f;
    [SerializeField, Tooltip("Movement speed multiplier while charging a jump.")]
    private float _ChargeMoveMultiplier = 0.4f;
    private JumpInputState _JumpState = JumpInputState.Idle;
    private float _HoldTimer;
    private float _ChargeTimer; 
    #endregion

    #region Catapult Jump
    [Header("Catapult Jump")]
    [SerializeField, Tooltip("Distance ahead where the anchors are planted.")]
    private float _AnchorDistance = 2.5f;
    [SerializeField, Tooltip("Maximum lateral distance the player can strafe from the anchor line.")]
    private float _AnchorMaxStrafe = 1.5f;
    [SerializeField, Tooltip("Maximum backward distance the player can pull back.")]
    private float _AnchorMaxPullback = 1.5f;
    [SerializeField, Tooltip("Minimum horizontal speed without pulling back.")]
    private float _CatapultMinHorizontalForce = 10f;
    [SerializeField, Tooltip("Maximum horizontal speed at full pullback.")]
    private float _CatapultMaxHorizontalForce = 22f;
    [SerializeField, Tooltip("Height reached by the catapult launch.")]
    private float _CatapultVerticalHeight = 3f;
    [SerializeField, Tooltip("Movement speed while strafing in catapult mode.")]
    private float _CatapultStrafeSpeed = 4f;
    [SerializeField, Tooltip("Duration during which horizontal input is locked after a catapult launch.")]
    private float _CatapultLockTime = 0.25f; 

    private bool _CrouchHeld;
    private bool _IsCatapulting;
    private Vector3 _AnchorPoint;
    private Vector3 _CatapultOrigin;
    private Vector3 _CatapultForward;
    private Vector3 _CatapultRight;
    private float _CatapultLockTimer;
    #endregion

    #region Audio
    [Header("Audio")]
    [SerializeField] private AudioSource _AudioSource;
    [SerializeField] private AudioClip _JumpClip;
    [SerializeField] private AudioClip _ChargeClip;
    [SerializeField] private AudioClip _CatapultAnchorClip;
    [SerializeField] private AudioClip _CatapultLaunchClip;
    #endregion

    
    public float VerticalVelocity { get; set; }
    public bool IsGrounded => _CharactereController.isGrounded;

    /// <summary>
    /// Initializes input, movement components and fallback audio resources.
    /// </summary>
    private void Awake()
    {
        _Control = new InputSystem_Actions();
        _CharactereController = GetComponent<CharacterController>();

        if (_AudioSource == null) _AudioSource = AudioPlaceholder.GetOrAddAudioSource(gameObject);
        if (_JumpClip == null) _JumpClip = AudioPlaceholder.CreateBeep(280f, 620f, 0.12f);
        if (_ChargeClip == null) _ChargeClip = AudioPlaceholder.CreateBeep(180f, 320f, 0.08f);
        if (_CatapultAnchorClip == null) _CatapultAnchorClip = AudioPlaceholder.CreateBeep(140f, 200f, 0.15f);
        if (_CatapultLaunchClip == null) _CatapultLaunchClip = AudioPlaceholder.CreateBeep(300f, 900f, 0.18f);
    }

    /// <summary>
    /// Enables the player input actions and subscribes to their events.
    /// </summary>
    private void OnEnable()
    {
        _Control.Player.Move.performed += HandleInput;
        _Control.Player.Move.canceled += HandleInput;
        _Control.Player.Move.Enable();

        _Control.Player.Jump.started += OnJumpStarted;
        _Control.Player.Jump.canceled += OnJumpCanceled;
        _Control.Player.Jump.Enable();

        _Control.Player.Crouch.started += OnCrouchStarted;
        _Control.Player.Crouch.canceled += OnCrouchCanceled;
        _Control.Player.Crouch.Enable();
    }


    /// <summary>
    /// Unsubscribes from and disables the player input actions.
    /// </summary>
    private void OnDisable()
    {
        _Control.Player.Move.performed -= HandleInput;
        _Control.Player.Move.canceled -= HandleInput;
        _Control.Player.Move.Disable();

        _Control.Player.Jump.started -= OnJumpStarted;
        _Control.Player.Jump.canceled -= OnJumpCanceled;
        _Control.Player.Jump.Disable();

        _Control.Player.Crouch.started -= OnCrouchStarted;
        _Control.Player.Crouch.canceled -= OnCrouchCanceled;
        _Control.Player.Crouch.Disable();
    }

    #region Jump
    /// <summary>
    /// Starts a jump request or begins buffering it when the player is airborne.
    /// If Crouch is held while grounded, enters catapult mode instead.
    /// </summary>
    private void OnJumpStarted(InputAction.CallbackContext ctx)
    {
        if (_CrouchHeld && IsGrounded)
        {
            EnterCatapult();
            return;
        }

        if (IsGrounded || _CoyoteTimer > 0f)
        {
            _JumpState = JumpInputState.PendingTap;
            _HoldTimer = 0f;
            _ChargeTimer = 0f;
            return;
        }

        _JumpBufferTimer = _JumpBufferTime;
    }

    /// <summary>
    /// Releases the jump input and determines whether to perform or cut a jump.
    /// If catapulting, cancels the catapult without launching.
    /// </summary>
    private void OnJumpCanceled(InputAction.CallbackContext ctx)
    {
        if (_IsCatapulting)
        {
            ExitCatapult();
            return;
        }

        if (_JumpState == JumpInputState.PendingTap)
        {
            _JumpState = JumpInputState.Idle;
            if (IsGrounded || _CoyoteTimer > 0f)
            {
                LaunchJump(_JumpHeight);
            }
            return;
        }

        if (_JumpState == JumpInputState.Charging)
        {
            float chargeRatio = _ChargeDuration > 0f ? Mathf.Clamp01(_ChargeTimer / _ChargeDuration) : 0f;
            float targetHeight = Mathf.Lerp(_JumpHeight, _ChargedJumpMaxHeight, chargeRatio);

            _JumpState = JumpInputState.Idle;
            _ChargeTimer = 0f;

            if (IsGrounded || _CoyoteTimer > 0f)
            {
                LaunchJump(targetHeight);
            }
            return;
        }

        if (VerticalVelocity > 0f)
        {
            VerticalVelocity *= _JumpCutMultiplier;
        }
    }

    /// <summary>
    /// Records that Crouch is held.
    /// </summary>
    private void OnCrouchStarted(InputAction.CallbackContext ctx)
    {
        _CrouchHeld = true;
    }

    /// <summary>
    /// Releases Crouch. If catapulting, launches the player.
    /// </summary>
    private void OnCrouchCanceled(InputAction.CallbackContext ctx)
    {
        _CrouchHeld = false;

        if (_IsCatapulting)
        {
            LaunchCatapult();
        }
    } 
    #endregion


    #region Update/FixedUpdate
    /// <summary>
    /// Updates jump states, gravity and player movement every frame.
    /// </summary>
    private void Update()
    {
        UpdateJumpTimers();
        UpdateJumpCharge();
        HandleJump();

        float gravityMultiplier = VerticalVelocity < 0f ? _FallGravityMultiplier : 1f;
        PhMotor.ApplyGravity(this, Time.deltaTime, gravityMultiplier);

        if (_WallCoyoteTimer > 0f && VerticalVelocity <= 0f)
        {
            // Apply the wall-stick delay only once for each wall contact.
            if (!_HasUsedWallStick)
            {
                _WallStickTimer = _WallStickTime;
                _HasUsedWallStick = true;
            }

            if (_WallStickTimer > 0f)
            {
                VerticalVelocity = 0f;
            }
            else if (VerticalVelocity < -_WallSlideMaxSpeed)
            {
                VerticalVelocity = -_WallSlideMaxSpeed;
            }
        }

        if (!_IsCatapulting) RotateTowardsMovement();

        MovePlayer();
    }

    /// <summary>
    /// Calculates horizontal velocity in the fixed update loop.
    /// </summary>
    private void FixedUpdate()
    {
        CalculateVelocity();
    } 
    #endregion

    /// <summary>
    /// Updates the movement direction from the input action value.
    /// </summary>
    private void HandleInput(InputAction.CallbackContext ctx)
    {
        Vector2 dir = ctx.ReadValue<Vector2>();
        _Dir.x = dir.x;
        _Dir.z = dir.y;
    }

    /// <summary>
    /// Smoothly moves the current velocity towards the requested velocity.
    /// In catapult mode, only lateral movement relative to the anchor direction is allowed.
    /// </summary>
    private void CalculateVelocity()
    {
        if (_WallJumpLockTimer > 0f) return;
        if (_CatapultLockTimer > 0f) return;

        Vector3 worldDir = GetWorldDir();

        if (_IsCatapulting)
        {
            float lateral = Vector3.Dot(worldDir, _CatapultRight); 
            float forward = Vector3.Dot(worldDir, _CatapultForward); 

            float currentForward = Vector3.Dot(transform.position - _CatapultOrigin, _CatapultForward);
            if (currentForward >= 0f && forward > 0f)
            {
                forward = 0f; 
            }

            Vector3 moveDir = _CatapultRight * lateral + _CatapultForward * forward;
            if (moveDir.sqrMagnitude > 1f) moveDir.Normalize();

            Vector3 targetVelocity = moveDir * _CatapultStrafeSpeed;
            float catapultRate = (moveDir.sqrMagnitude > 0.01f) ? _Acceleration : _Friction;
            _Velocity = Vector3.MoveTowards(_Velocity, targetVelocity, catapultRate * Time.deltaTime);
            return;
        }

        Vector3 baseTargetVelocity = worldDir * _Speed; 
        if (_JumpState == JumpInputState.Charging && IsGrounded)
        {
            baseTargetVelocity *= _ChargeMoveMultiplier;
        }
        
        float rate = (worldDir.magnitude > 0.01f) ? _Acceleration : _Friction; 

        _Velocity = Vector3.MoveTowards(_Velocity, baseTargetVelocity, rate * Time.deltaTime);        
    }

    /// <summary>
    /// Applies horizontal and vertical movement through the CharacterController.
    /// In catapult mode, clamps the player within the allowed lateral range.
    /// </summary>
    private void MovePlayer()
    {
        Vector3 motion = _Velocity + Vector3.up * VerticalVelocity;
        _CharactereController.Move(motion * Time.deltaTime);

        if (_IsCatapulting)
        {
            ClampCatapultPosition();
        }
    }

    /// <summary>
    /// Clamps the player position so they cannot move beyond the lateral strafe limit.
    /// </summary>
    private void ClampCatapultPosition()
    {
        Vector3 offset = transform.position - _CatapultOrigin;
        float lateral = Vector3.Dot(offset, _CatapultRight);
        float forward = Vector3.Dot(offset, _CatapultForward);

        lateral = Mathf.Clamp(lateral, -_AnchorMaxStrafe, _AnchorMaxStrafe);
        forward = Mathf.Clamp(forward, -_AnchorMaxPullback, 0f);

        Vector3 clampedPos = _CatapultOrigin
            + _CatapultRight * lateral
            + _CatapultForward * forward;
        clampedPos.y = transform.position.y;

        transform.position = clampedPos;
    }

    /// <summary>
    /// Updates the timers used for coyote time, jump buffering and wall jumps.
    /// </summary>
    private void UpdateJumpTimers()
    {
        if (IsGrounded)
        {
            _CoyoteTimer = _CoyoteTime;
            _AirJumpsRemaining = _MaxAirJumps;
            _WallCoyoteTimer = 0f;
            _WallStickTimer = 0f;
            _HasUsedWallStick = false;
        }
        else
        {
            _CoyoteTimer -= Time.deltaTime;
            _WallCoyoteTimer -= Time.deltaTime;
            _WallStickTimer -= Time.deltaTime;
        }

        _JumpBufferTimer -= Time.deltaTime;
        _WallJumpLockTimer -= Time.deltaTime;
        _CatapultLockTimer -= Time.deltaTime;
    }

    /// <summary>
    /// Updates the current charged-jump state while the input is held.
    /// </summary>
    private void UpdateJumpCharge()
    {
        if (_JumpState == JumpInputState.Idle) return;

        if (!IsGrounded && _CoyoteTimer <= 0f)
        {
            _JumpState = JumpInputState.Idle;
            _ChargeTimer = 0f;
            return;
        }

        if (_JumpState == JumpInputState.PendingTap)
        {
            _HoldTimer += Time.deltaTime;
            if (_HoldTimer >= _HoldThreshold)
            {
                _JumpState = JumpInputState.Charging;
                AudioPlaceholder.PlayOneShotWithPitch(_AudioSource, _ChargeClip);
            }
        }
        else if (_JumpState == JumpInputState.Charging)
        {
            _ChargeTimer = Mathf.Min(_ChargeTimer + Time.deltaTime, _ChargeDuration);
        }
    }

    /// <summary>
    /// Consumes a buffered jump request when a valid jump is available.
    /// </summary>
    private void HandleJump()
    {
        if (_JumpBufferTimer <= 0f) return;

        if (_CoyoteTimer > 0f)
        {
            LaunchJump(_JumpHeight);
        }
        else if (_WallCoyoteTimer > 0f)
        {
            LaunchWallJump();
        }
        else if (_AirJumpsRemaining > 0)
        {
            _AirJumpsRemaining--;
            LaunchJump(_DoubleJumpHeight);
        }
    }

    /// <summary>
    /// Applies the vertical and horizontal impulses of a wall jump.
    /// </summary>
    private void LaunchWallJump()
    {
        LaunchJump(_WallJumpHeight);
        _Velocity = _WallNormal * _WallJumpPushForce;
        _WallCoyoteTimer = 0f;
        _WallStickTimer = 0f;
        _HasUsedWallStick = false;
        _WallJumpLockTimer = _WallJumpLockTime;
    }

    /// <summary>
    /// Records valid wall contacts for wall sliding and wall jumping.
    /// </summary>
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (IsGrounded) return;
        if (Mathf.Abs(hit.normal.y) >= 0.2f) return;
        if ((_WallLayer.value & (1 << hit.gameObject.layer)) == 0) return;

        Vector3 nextNormal = new Vector3(hit.normal.x, 0f, hit.normal.z).normalized;
        if (_WallCoyoteTimer <= 0f || Vector3.Dot(_WallNormal, nextNormal) < 0.9f)
        {
            _HasUsedWallStick = false;
        }

        _WallNormal = nextNormal;
        _WallCoyoteTimer = _WallCoyoteTime;
    }

    /// <summary>
    /// Launches a jump using the velocity required for the requested height.
    /// </summary>
    private void LaunchJump(float height)
    {
        VerticalVelocity = PhMotor.GetJumpVelocity(height);
        _JumpBufferTimer = 0f;
        _CoyoteTimer = 0f;

        AudioPlaceholder.PlayOneShotWithPitch(_AudioSource, _JumpClip);
    }

    /// <summary>
    /// Launches the player vertically and restores the available air jump.
    /// </summary>
    public void Bounce(float bounceHeight)
    {
        LaunchJump(bounceHeight);
        _AirJumpsRemaining = _MaxAirJumps;
    }

    #region Catapult

    /// <summary>
    /// Plants anchors ahead of the player and enters catapult mode.
    /// </summary>
    private void EnterCatapult()
    {
        _IsCatapulting = true;


        _CatapultForward = new Vector3(transform.forward.x, 0f, transform.forward.z).normalized;
        if (_CatapultForward.sqrMagnitude < 0.01f)
        {
            _CatapultForward = Vector3.forward;
        }
        _CatapultRight = Vector3.Cross(Vector3.up, _CatapultForward).normalized;

        _CatapultOrigin = transform.position;
        _AnchorPoint = _CatapultOrigin + _CatapultForward * _AnchorDistance;

        AudioPlaceholder.PlayOneShotWithPitch(_AudioSource, _CatapultAnchorClip);
    }

    /// <summary>
    /// Exits catapult mode without launching the player.
    /// </summary>
    private void ExitCatapult()
    {
        _IsCatapulting = false;
        _Velocity = Vector3.zero;
    }

    /// <summary>
    /// Launches the player towards the anchor point and exits catapult mode.
    /// The direction is determined by the vector from the player's current position to the anchor.
    /// </summary>
    private void LaunchCatapult()
    {
        Vector3 toAnchor = _AnchorPoint - transform.position;
        toAnchor.y = 0f;

        Vector3 launchDir = toAnchor.sqrMagnitude > 0.001f
            ? toAnchor.normalized
            : _CatapultForward;

        float pullback = Mathf.Max(0f, -Vector3.Dot(transform.position - _CatapultOrigin, _CatapultForward));
        float pullbackRatio = _AnchorMaxPullback > 0f ? Mathf.Clamp01(pullback / _AnchorMaxPullback) : 0f;
        float horizontalForce = Mathf.Lerp(_CatapultMinHorizontalForce, _CatapultMaxHorizontalForce, pullbackRatio);

        _Velocity = launchDir * horizontalForce;

        VerticalVelocity = PhMotor.GetJumpVelocity(_CatapultVerticalHeight);
        _CoyoteTimer = 0f;
        _JumpBufferTimer = 0f;
        _CatapultLockTimer = _CatapultLockTime;

        _IsCatapulting = false;

        AudioPlaceholder.PlayOneShotWithPitch(_AudioSource, _CatapultLaunchClip);
    }

    /// <summary>
    /// Draws the catapult anchors and strafe range in the Scene view.
    /// </summary>
    private void OnDrawGizmosSelected()
    {
        if (!_IsCatapulting) return;

        Gizmos.color = Color.cyan;
        Gizmos.DrawSphere(_AnchorPoint, 0.15f);

        Gizmos.color = Color.green;
        Vector3 left = _CatapultOrigin - _CatapultRight * _AnchorMaxStrafe;
        Vector3 right = _CatapultOrigin + _CatapultRight * _AnchorMaxStrafe;
        Vector3 backward = _CatapultOrigin - _CatapultForward * _AnchorMaxPullback;
        Gizmos.DrawLine(left, right);
        Gizmos.DrawLine(transform.position, backward);

        Gizmos.color = Color.magenta;
        Gizmos.DrawLine(transform.position, _AnchorPoint);
    }

    #endregion


    #region Camera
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

    /// <summary>
    /// Converts the input direction into a world direction relative to the camera.
    /// Falls back to the raw input if no camera is found.
    /// </summary>
    private Vector3 GetWorldDir()
    {
        Transform cam = CameraTransform;
        if (cam == null) return _Dir;

        Vector3 cameraForward = cam.forward;
        cameraForward.y = 0f;
        cameraForward.Normalize();

        Vector3 cameraRight = cam.right;
        cameraRight.y = 0f;
        cameraRight.Normalize();

        return cameraRight * _Dir.x + cameraForward * _Dir.z;
    }

    /// <summary>
    /// Turns the player towards its horizontal movement direction.
    /// </summary>
    private void RotateTowardsMovement()
    {
        Vector3 flatVelocity = new Vector3(_Velocity.x, 0f, _Velocity.z);
        if (flatVelocity.sqrMagnitude <= 0.5f) return;

        Quaternion targetRotation = Quaternion.LookRotation(flatVelocity);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, _TurnSpeed * Time.deltaTime);
    }
    #endregion
}
