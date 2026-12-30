using UnityEngine;

/// <summary>
/// Lava that floods the floors behind the player at each checkpoint,
/// then chases the player during the last climb.
/// </summary>
public class RisingLava : MonoBehaviour
{
    [SerializeField] private PlayerRespawn _Player;
    [SerializeField, Tooltip("Distance kept under the respawn point of the last checkpoint.")]
    private float _Margin = 2.3f;
    [SerializeField, Tooltip("Rising speed after a checkpoint.")]
    private float _FloodSpeed = 1.5f;

    [Header("Chase")]
    [SerializeField, Tooltip("The chase starts when the player goes above this height.")]
    private float _ChaseStart = 32f;
    [SerializeField, Tooltip("Height where the chase stops.")]
    private float _ChaseEnd = 43f;
    [SerializeField, Tooltip("Rising speed during the chase. Lower is easier.")]
    private float _ChaseSpeed = 0.8f;

    private float _HalfHeight;
    private float _FloodHeight;
    private float _Height;

    private void Awake()
    {
        _HalfHeight = transform.localScale.y / 2f;
        _Height = _FloodHeight = transform.position.y + _HalfHeight;
    }

    private void OnEnable()
    {
        _Player.OnCheckpoint += Flood;
        _Player.OnRespawned += ResetHeight;
    }

    private void OnDisable()
    {
        _Player.OnCheckpoint -= Flood;
        _Player.OnRespawned -= ResetHeight;
    }

    private void Update()
    {
        bool isChasing = _Player.transform.position.y > _ChaseStart && _Height < _ChaseEnd;

        if (isChasing) _Height += _ChaseSpeed * Time.deltaTime;
        else if (_Height < _FloodHeight) _Height += _FloodSpeed * Time.deltaTime;

        Move();
    }

    private void Move()
    {
        Vector3 position = transform.position;
        position.y = _Height - _HalfHeight;
        transform.position = position;
    }

    private void Flood()
    {
        _FloodHeight = Mathf.Max(_FloodHeight, _Player.RespawnPosition.y - _Margin);
    }

    // Gives back the time lost during the chase.
    private void ResetHeight()
    {
        _Height = Mathf.Min(_Height, _FloodHeight);
        Move();
    }
}
