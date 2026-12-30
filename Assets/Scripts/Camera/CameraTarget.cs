using UnityEngine;

/// <summary>
/// Point followed by the Cinemachine camera. Must stay at the root of the scene.
/// Follows the player closely on the horizontal plane but heavily smooths the vertical axis.
/// </summary>
[DefaultExecutionOrder(-10)]
public class CameraTarget : MonoBehaviour
{
    [Header("References")]
    [SerializeField, Tooltip("Player transform to follow.")]
    private Transform _Player;
    [SerializeField, Tooltip("Player CharacterController, used for grounded state and velocity.")]
    private CharacterController _Controller;
    [SerializeField, Tooltip("Followed point relative to the player's pivot, which is the center of the capsule.")]
    private Vector3 _Offset = new Vector3(0f, 0.4f, 0f);

    [Header("Horizontal")]
    [SerializeField, Tooltip("Horizontal smoothing time. Lower is more rigid.")]
    private float _HorizontalSmoothTime = 0.08f;

    [Header("Vertical")]
    [SerializeField, Tooltip("Vertical smoothing time while the player is grounded.")]
    private float _GroundedSmoothTime = 0.25f;
    [SerializeField, Tooltip("Vertical smoothing time while the player is airborne.")]
    private float _AirSmoothTime = 0.45f;
    [SerializeField, Tooltip("Distance the player can rise above the target before the camera follows.")]
    private float _FreeRiseDistance = 1.5f;
    [SerializeField, Tooltip("Distance the player can fall below the target before the camera follows.")]
    private float _FreeFallDistance = 2.5f;

    [Header("Look Ahead")]
    [SerializeField, Tooltip("Maximum anticipation distance in the movement direction.")]
    private float _LookAheadDistance = 1.5f;
    [SerializeField, Tooltip("Time needed to reach the anticipation distance.")]
    private float _LookAheadSmoothTime = 0.5f;
    [SerializeField, Tooltip("Horizontal speed considered as full speed.")]
    private float _MaxSpeedReference = 5f;

    private float _Y;
    private float _YVelocity;
    private Vector3 _HorizontalPosition;
    private Vector3 _HorizontalVelocity;
    private Vector3 _LookAhead;
    private Vector3 _LookAheadVelocity;

    /// <summary>
    /// Places the target on the player to avoid a camera slide at startup.
    /// </summary>
    private void Start()
    {
        Vector3 start = _Player.position + _Offset;
        _Y = start.y;
        _HorizontalPosition = new Vector3(start.x, 0f, start.z);
        transform.position = start;
    }

    /// <summary>
    /// Updates the target position after the player has moved.
    /// </summary>
    private void LateUpdate()
    {
        Vector3 target = _Player.position + _Offset;

        UpdateVertical(target.y);
        UpdateHorizontal(target);
        UpdateLookAhead();

        transform.position = new Vector3(_HorizontalPosition.x, _Y, _HorizontalPosition.z) + _LookAhead;
    }

    /// <summary>
    /// Smooths the vertical position. While airborne, the target stays still
    /// as long as the player remains inside the free rise/fall zone.
    /// </summary>
    private void UpdateVertical(float targetY)
    {
        bool grounded = _Controller.isGrounded;

        float desiredY = grounded
            ? targetY
            : Mathf.Clamp(_Y, targetY - _FreeRiseDistance, targetY + _FreeFallDistance);

        float smoothTime = grounded ? _GroundedSmoothTime : _AirSmoothTime;
        _Y = Mathf.SmoothDamp(_Y, desiredY, ref _YVelocity, smoothTime);
    }

    /// <summary>
    /// Smooths the position on the horizontal plane.
    /// </summary>
    private void UpdateHorizontal(Vector3 target)
    {
        Vector3 flatTarget = new Vector3(target.x, 0f, target.z);
        _HorizontalPosition = Vector3.SmoothDamp(_HorizontalPosition, flatTarget, ref _HorizontalVelocity, _HorizontalSmoothTime);
    }

    /// <summary>
    /// Shifts the target ahead of the player according to its horizontal speed.
    /// </summary>
    private void UpdateLookAhead()
    {
        Vector3 velocity = _Controller.velocity;
        velocity.y = 0f;

        float speedRatio = Mathf.Clamp01(velocity.magnitude / _MaxSpeedReference);
        Vector3 desiredLookAhead = velocity.sqrMagnitude > 0.01f
            ? velocity.normalized * (_LookAheadDistance * speedRatio)
            : Vector3.zero;

        _LookAhead = Vector3.SmoothDamp(_LookAhead, desiredLookAhead, ref _LookAheadVelocity, _LookAheadSmoothTime);
    }
}