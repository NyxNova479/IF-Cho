using UnityEngine;

/// <summary>
/// Trigger that moves the player's respawn position. Placed on the cold zones.
/// </summary>
public class Checkpoint : MonoBehaviour
{
    [SerializeField, Tooltip("Where the player comes back after dying.")]
    private Transform _RespawnPoint;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out PlayerRespawn player)) player.SetCheckpoint(_RespawnPoint.position);
    }
}
