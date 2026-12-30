using UnityEngine;

/// <summary>
/// Trigger that kills the player on contact: lava and burning steam.
/// </summary>
public class KillZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out PlayerRespawn player)) player.Kill();
    }
}
