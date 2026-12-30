using TMPro;
using UnityEngine;

/// <summary>
/// Shows a short message when the player dies, reaches a checkpoint or presses a switch.
/// </summary>
public class GameMessages : MonoBehaviour
{
    [SerializeField] private TMP_Text _Text;
    [SerializeField, Tooltip("Time a message stays on screen.")]
    private float _Duration = 1.5f;
    [SerializeField, Tooltip("One is picked at random at each death.")]
    private string[] _DeathMessages = { "Fondu !", "Liquéfié !", "Évaporé !" };
    [SerializeField] private string _CheckpointMessage = "Un peu de fraîcheur !";
    [SerializeField] private string _SwitchMessage = "Clic !";

    private PlayerRespawn _Player;
    private float _Timer;

    private void Awake()
    {
        _Player = FindFirstObjectByType<PlayerRespawn>();
        _Text.alpha = 0f;
    }

    private void OnEnable()
    {
        _Player.OnDied += ShowDeath;
        _Player.OnCheckpoint += ShowCheckpoint;
        ObjectSwitch.OnPressed += ShowSwitch;
    }

    private void OnDisable()
    {
        _Player.OnDied -= ShowDeath;
        _Player.OnCheckpoint -= ShowCheckpoint;
        ObjectSwitch.OnPressed -= ShowSwitch;
    }

    private void Update()
    {
        _Timer -= Time.deltaTime;

        // Pops in, then fades out during the last half second.
        _Text.alpha = Mathf.Clamp01(_Timer / 0.5f);
        _Text.transform.localScale = Vector3.MoveTowards(_Text.transform.localScale, Vector3.one, 4f * Time.deltaTime);
    }

    private void ShowDeath() => Show(_DeathMessages[Random.Range(0, _DeathMessages.Length)]);
    private void ShowCheckpoint() => Show(_CheckpointMessage);
    private void ShowSwitch() => Show(_SwitchMessage);

    private void Show(string message)
    {
        _Text.text = message;
        _Text.transform.localScale = Vector3.one * 1.5f;
        _Timer = _Duration;
    }
}
