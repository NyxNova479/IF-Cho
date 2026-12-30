using UnityEngine;

/// <summary>
/// Trigger that pushes the player while it is inside.
/// </summary>
public class WindArea : MonoBehaviour
{
    [SerializeField, Tooltip("Velocity added to the player inside the wind.")]
    private Vector3 _Wind = new Vector3(2.5f, 0f, 0f);

    private PlayerMovement _Player;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out PlayerMovement player)) return;

        _Player = player;
        _Player.Wind = _Wind;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out PlayerMovement _)) StopWind();
    }

    // Unity doesn't call OnTriggerExit when the area is turned off with the player inside.
    private void OnDisable()
    {
        StopWind();
    }

    private void StopWind()
    {
        if (_Player != null) _Player.Wind = Vector3.zero;
        _Player = null;
    }
}
