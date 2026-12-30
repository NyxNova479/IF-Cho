using UnityEngine;

/// <summary>
/// Object the player can push (the eraser). Goes back to its place when it falls or when the player dies.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class PushableObject : MonoBehaviour
{
    [SerializeField, Tooltip("Player whose death resets the object.")]
    private PlayerRespawn _Player;
    [SerializeField, Tooltip("Height under which the object is considered lost.")]
    private float _MinHeight = -1f;

    private Rigidbody _Body;
    private Vector3 _StartPosition;
    private Quaternion _StartRotation;

    private void Awake()
    {
        _Body = GetComponent<Rigidbody>();
        _StartPosition = transform.position;
        _StartRotation = transform.rotation;
    }

    private void OnEnable()
    {
        _Player.OnRespawned += ResetObject;
    }

    private void OnDisable()
    {
        _Player.OnRespawned -= ResetObject;
    }

    private void FixedUpdate()
    {
        if (_Body.position.y < _MinHeight) ResetObject();
    }

    private void ResetObject()
    {
        _Body.position = _StartPosition;
        _Body.rotation = _StartRotation;
        _Body.linearVelocity = Vector3.zero;
        _Body.angularVelocity = Vector3.zero;
    }
}
