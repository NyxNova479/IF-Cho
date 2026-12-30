using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// End of the game: outside, the player gets back to its normal size, then the end screen opens.
/// </summary>
public class Ending : MonoBehaviour
{
    [SerializeField, Tooltip("Collider of the LevelExit, turned on at the very end.")]
    private Collider _Exit;
    [SerializeField] private TMP_Text _Text;
    [SerializeField] private string[] _Lines = { "Ah.", "C'était juste ma maison.", "Et dehors, il fait encore plus chaud." };
    [SerializeField] private float _LineTime = 2.2f;
    [SerializeField, Tooltip("Size of the player at the end.")]
    private float _Size = 5f;
    [SerializeField] private float _GrowTime = 2f;

    private bool _IsPlaying;

    private void OnTriggerEnter(Collider other)
    {
        if (_IsPlaying || !other.TryGetComponent(out PlayerMovement player)) return;

        _IsPlaying = true;
        StartCoroutine(Play(player));
    }

    private IEnumerator Play(PlayerMovement player)
    {
        player.enabled = false;
        PlayerTemperature temperature = player.GetComponent<PlayerTemperature>();
        temperature.enabled = false;

        // Grows from the feet, and turns red: the heat goes up to the maximum.
        Transform body = player.transform;
        float ground = body.position.y - body.localScale.y;
        for (float size = 1f; size < _Size; size += (_Size - 1f) / _GrowTime * Time.deltaTime)
        {
            body.localScale = Vector3.one * size;
            body.position = new Vector3(body.position.x, ground + size, body.position.z);
            temperature.AddHeat(PlayerTemperature.MaxTemperature / _GrowTime * Time.deltaTime);
            yield return null;
        }

        foreach (string line in _Lines)
        {
            _Text.text = line;
            yield return new WaitForSeconds(_LineTime);
        }

        _Exit.enabled = true;
    }
}
