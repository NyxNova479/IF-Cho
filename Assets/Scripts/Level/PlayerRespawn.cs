using System;
using UnityEngine;

/// <summary>
/// Kills the player (lava, steam, overheating) and brings it back to the last checkpoint.
/// </summary>
[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(PlayerTemperature))]
public class PlayerRespawn : MonoBehaviour
{
    private PlayerMovement _Movement;
    private PlayerTemperature _Temperature;
    private Vector3 _RespawnPosition;

    /// <summary>Raised after each respawn, so that objects can go back to their place.</summary>
    public event Action OnRespawned;

    private void Awake()
    {
        _Movement = GetComponent<PlayerMovement>();
        _Temperature = GetComponent<PlayerTemperature>();
        _RespawnPosition = transform.position;
    }

    private void OnEnable()
    {
        _Temperature.OnBurned += Kill;
    }

    private void OnDisable()
    {
        _Temperature.OnBurned -= Kill;
    }

    public void SetCheckpoint(Vector3 position)
    {
        _RespawnPosition = position;
    }

    public void Kill()
    {
        _Movement.Teleport(_RespawnPosition);
        _Temperature.ResetTemperature();
        OnRespawned?.Invoke();
    }
}
