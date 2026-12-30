using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Shows the player's heat: a bar, a short comment, and a red screen border when it gets dangerous.
/// </summary>
public class HeatGauge : MonoBehaviour
{
    [SerializeField, Tooltip("Object shaken when the player is hot.")]
    private RectTransform _Gauge;
    [SerializeField, Tooltip("Colored part of the bar. Its right anchor follows the heat.")]
    private Image _Fill;
    [SerializeField, Tooltip("Round part of the thermometer.")]
    private Image _Bulb;
    [SerializeField] private TMP_Text _Comment;
    [SerializeField, Tooltip("Full screen red border.")]
    private Image _Vignette;
    [SerializeField, Tooltip("Color of the bar, from cold to hot.")]
    private Gradient _Colors;
    [SerializeField, Tooltip("Shake distance when the jetpack is cut.")]
    private float _ShakeDistance = 6f;

    private PlayerTemperature _Player;
    private Vector2 _GaugePosition;

    private void Awake()
    {
        _Player = FindFirstObjectByType<PlayerTemperature>();
        _GaugePosition = _Gauge.anchoredPosition;
    }

    private void Update()
    {
        float heat = _Player.CurrentTemperature / PlayerTemperature.MaxTemperature;

        _Fill.rectTransform.anchorMax = new Vector2(heat, 1f);
        _Fill.color = _Bulb.color = _Colors.Evaluate(heat);
        _Comment.text = GetComment();

        // Nothing under 60, half visible at 100, fully visible just before burning.
        Color border = _Vignette.color;
        border.a = Mathf.InverseLerp(0.6f, 1f, heat) * 0.5f + _Player.BurnProgress * 0.5f;
        _Vignette.color = border;

        bool isShaking = _Player.IsOverheated && Time.timeScale > 0f;
        _Gauge.anchoredPosition = _GaugePosition + (isShaking ? Random.insideUnitCircle * _ShakeDistance : Vector2.zero);
    }

    private string GetComment()
    {
        if (_Player.IsOverheated) return "CLIM COUPÉE !";

        switch (_Player.CurrentState)
        {
            case TemperatureState.Cold: return "Au frais";
            case TemperatureState.Hot: return "Ça chauffe !";
            default: return "Il fait lourd";
        }
    }
}
