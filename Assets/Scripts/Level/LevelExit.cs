using System;
using UnityEngine;

/// <summary>
/// End of the level: stops the player. The menu then shows the end screen.
/// </summary>
public class LevelExit : MonoBehaviour
{
    [SerializeField, Tooltip("Next scene. Must be in the Build Profiles. Leave empty for none.")]
    private string _NextScene;

    public string NextScene => _NextScene;

    /// <summary>Raised when the player reaches the exit.</summary>
    public event Action OnFinished;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out PlayerMovement player)) return;

        player.enabled = false;
        player.GetComponent<PlayerTemperature>().enabled = false;
        OnFinished?.Invoke();
    }
}
