using UnityEngine;

/// <summary>
/// Platform that sinks while the player stands on it, then comes back up (floating potatoes, lids).
/// Needs a trigger just above its surface to feel the player.
/// </summary>
public class SinkingPlatform : MonoBehaviour
{
    [SerializeField, Tooltip("Sinking speed.")]
    private float _SinkSpeed = 0.7f;
    [SerializeField, Tooltip("Speed at which the platform comes back up.")]
    private float _RiseSpeed = 1.5f;
    [SerializeField, Tooltip("Maximum sinking distance.")]
    private float _MaxDepth = 2f;

    private float _StartHeight;
    private float _LastContact = -1f;

    private void Awake()
    {
        _StartHeight = transform.position.y;
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.TryGetComponent(out PlayerMovement _)) _LastContact = Time.time;
    }

    private void Update()
    {
        bool hasPlayer = Time.time - _LastContact < 0.3f;

        Vector3 position = transform.position;
        position.y = Mathf.MoveTowards(
            position.y,
            hasPlayer ? _StartHeight - _MaxDepth : _StartHeight,
            (hasPlayer ? _SinkSpeed : _RiseSpeed) * Time.deltaTime);
        transform.position = position;
    }
}
