using Unity.Cinemachine;
using UnityEngine;

/// <summary>
/// Adds feedback to the camera: speed-based field of view, zoom while charging
/// or catapulting, and an impulse on hard landings.
/// Requires a CinemachineImpulseListener on the CinemachineCamera.
/// </summary>
[RequireComponent(typeof(CinemachineCamera))]
[RequireComponent(typeof(CinemachineImpulseSource))]
public class CameraFeel : MonoBehaviour
{
    [Header("References")]
    [SerializeField, Tooltip("Player used to read the movement states.")]
    private PlayerMovement _Player;
    [SerializeField, Tooltip("Player CharacterController, used to read the velocity.")]
    private CharacterController _Controller;

    [Header("Field Of View")]
    [SerializeField, Tooltip("Field of view when the player is standing still.")]
    private float _BaseFov = 55f;
    [SerializeField, Tooltip("Field of view added at full speed.")]
    private float _SpeedFovBoost = 10f;
    [SerializeField, Tooltip("Horizontal speed considered as full speed.")]
    private float _MaxSpeedReference = 12f;
    [SerializeField, Tooltip("Field of view removed while charging a jump.")]
    private float _ChargeFovReduction = 6f;
    [SerializeField, Tooltip("Field of view removed while in catapult mode.")]
    private float _CatapultFovReduction = 8f;
    [SerializeField, Tooltip("Smoothing time of the field of view.")]
    private float _FovSmoothTime = 0.25f;

    [Header("Landing")]
    [SerializeField, Tooltip("Minimum fall speed that triggers an impulse.")]
    private float _MinLandingSpeed = 8f;
    [SerializeField, Tooltip("Fall speed that gives the strongest impulse.")]
    private float _MaxLandingSpeed = 25f;
    [SerializeField, Tooltip("Impulse force at maximum landing speed.")]
    private float _MaxLandingImpulse = 0.4f;

    private CinemachineCamera _Camera;
    private CinemachineImpulseSource _ImpulseSource;
    private float _CurrentFov;
    private float _FovVelocity;
    private bool _WasGrounded;
    private float _PeakFallSpeed;

    /// <summary>
    /// Caches the required components.
    /// </summary>
    private void Awake()
    {
        _Camera = GetComponent<CinemachineCamera>();
        _ImpulseSource = GetComponent<CinemachineImpulseSource>();
        _CurrentFov = _BaseFov;
    }

    /// <summary>
    /// Updates the camera feedback after the player has moved.
    /// </summary>
    private void LateUpdate()
    {
        UpdateFov();
        UpdateLanding();
    }

    /// <summary>
    /// Smoothly adapts the field of view to the player speed and state.
    /// </summary>
    private void UpdateFov()
    {
        Vector3 velocity = _Controller.velocity;
        velocity.y = 0f;

        float speedRatio = Mathf.Clamp01(velocity.magnitude / _MaxSpeedReference);
        float targetFov = _BaseFov + _SpeedFovBoost * speedRatio;

        if (_Player.IsCatapulting) targetFov -= _CatapultFovReduction;
        else if (_Player.IsCharging) targetFov -= _ChargeFovReduction;

        _CurrentFov = Mathf.SmoothDamp(_CurrentFov, targetFov, ref _FovVelocity, _FovSmoothTime);

        LensSettings lens = _Camera.Lens;
        lens.FieldOfView = _CurrentFov;
        _Camera.Lens = lens;
    }

    /// <summary>
    /// Tracks the fastest fall of the current airtime and triggers an impulse on landing.
    /// </summary>
    private void UpdateLanding()
    {
        bool grounded = _Player.IsGrounded;

        if (!grounded)
        {
            _PeakFallSpeed = Mathf.Max(_PeakFallSpeed, -_Player.VerticalVelocity);
        }
        else if (!_WasGrounded)
        {
            if (_PeakFallSpeed >= _MinLandingSpeed)
            {
                float strength = Mathf.InverseLerp(_MinLandingSpeed, _MaxLandingSpeed, _PeakFallSpeed);
                _ImpulseSource.GenerateImpulseWithForce(strength * _MaxLandingImpulse);
            }
            _PeakFallSpeed = 0f;
        }

        _WasGrounded = grounded;
    }
}