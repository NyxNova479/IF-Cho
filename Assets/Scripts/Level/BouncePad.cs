using UnityEngine;

/// <summary>
/// Trigger that throws the player upwards (the sponge).
/// </summary>
public class BouncePad : MonoBehaviour
{
    [SerializeField, Tooltip("Height reached by the player.")]
    private float _Height = 6.5f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out PlayerMovement player)) player.Bounce(_Height);
    }
}
