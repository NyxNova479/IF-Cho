using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// End of the level: stops the player, shows a message, then loads the next scene if there is one.
/// </summary>
public class LevelExit : MonoBehaviour
{
    [SerializeField, Tooltip("Message shown when the level is finished.")]
    private GameObject _Message;
    [SerializeField, Tooltip("Next scene. Must be in the Build Profiles. Leave empty for none.")]
    private string _NextScene;
    [SerializeField, Tooltip("Time before the next scene.")]
    private float _Delay = 2f;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out PlayerMovement player)) return;

        player.enabled = false;
        player.GetComponent<PlayerTemperature>().enabled = false;
        _Message.SetActive(true);

        if (!string.IsNullOrEmpty(_NextScene)) Invoke(nameof(LoadNextScene), _Delay);
    }

    private void LoadNextScene()
    {
        SceneManager.LoadScene(_NextScene);
    }
}
