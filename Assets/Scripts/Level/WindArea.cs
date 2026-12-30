using UnityEngine;

/// <summary>
/// Trigger that pushes the player while it is inside.
/// </summary>
public class WindArea : MonoBehaviour
{
    [SerializeField, Tooltip("Velocity added to the player inside the wind.")]
    private Vector3 _Wind = new Vector3(2.5f, 0f, 0f);

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out PlayerMovement player)) player.Wind = _Wind;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out PlayerMovement player)) player.Wind = Vector3.zero;
    }
}
