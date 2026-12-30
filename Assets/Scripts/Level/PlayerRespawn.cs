using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Kills the player (lava, steam, overheating) and brings it back to the last checkpoint.
/// </summary>
[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(PlayerTemperature))]
public class PlayerRespawn : MonoBehaviour
{
    [SerializeField, Tooltip("Time between the death and the respawn.")]
    private float _DeathTime = 0.7f;

    private PlayerMovement _Movement;
    private PlayerTemperature _Temperature;
    private Renderer _Renderer;
    private Vector3 _RespawnPosition;
    private bool _IsDead;

    /// <summary>Where the player comes back after dying.</summary>
    public Vector3 RespawnPosition => _RespawnPosition;

    /// <summary>Raised when the player dies, before it moves back to the checkpoint.</summary>
    public event Action OnDied;

    /// <summary>Raised after each respawn, so that objects can go back to their place.</summary>
    public event Action OnRespawned;

    /// <summary>Raised when the player reaches another checkpoint.</summary>
    public event Action OnCheckpoint;

    private void Awake()
    {
        _Movement = GetComponent<PlayerMovement>();
        _Temperature = GetComponent<PlayerTemperature>();
        _Renderer = GetComponent<Renderer>();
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
        if (position == _RespawnPosition) return;

        _RespawnPosition = position;
        OnCheckpoint?.Invoke();
    }

    public void Kill()
    {
        if (!_IsDead) StartCoroutine(DieAndRespawn());
    }

    private IEnumerator DieAndRespawn()
    {
        SetAlive(false);
        OnDied?.Invoke();

        yield return new WaitForSeconds(_DeathTime);

        _Movement.Teleport(_RespawnPosition);
        _Temperature.ResetTemperature();
        SetAlive(true);
        OnRespawned?.Invoke();
    }

    /// <summary>
    /// Hides and freezes the player while it is dead.
    /// </summary>
    private void SetAlive(bool isAlive)
    {
        _IsDead = !isAlive;
        _Movement.enabled = isAlive;
        _Temperature.enabled = isAlive;
        _Renderer.enabled = isAlive;
    }
}
