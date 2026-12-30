using Unity.Cinemachine;
using UnityEngine;

/// <summary>
/// Adds feedback to the camera: field of view based on speed and jetpack thrust.
/// </summary>
[RequireComponent(typeof(CinemachineCamera))]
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
    private float _MaxSpeedReference = 5f;
    [SerializeField, Tooltip("Field of view added while the jetpack is thrusting.")]
    private float _ThrustFovBoost = 6f;
    [SerializeField, Tooltip("Smoothing time of the field of view.")]
    private float _FovSmoothTime = 0.25f;

    private CinemachineCamera _Camera;
    private float _CurrentFov;
    private float _FovVelocity;

    /// <summary>
    /// Caches the required components.
    /// </summary>
    private void Awake()
    {
        _Camera = GetComponent<CinemachineCamera>();
        _CurrentFov = _BaseFov;
    }

    /// <summary>
    /// Updates the camera feedback after the player has moved.
    /// </summary>
    private void LateUpdate()
    {
        UpdateFov();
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

        if (_Player.IsThrusting) targetFov += _ThrustFovBoost;

        _CurrentFov = Mathf.SmoothDamp(_CurrentFov, targetFov, ref _FovVelocity, _FovSmoothTime);

        LensSettings lens = _Camera.Lens;
        lens.FieldOfView = _CurrentFov;
        _Camera.Lens = lens;
    }
}
