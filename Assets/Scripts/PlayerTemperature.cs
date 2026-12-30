using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The player's only gauge: 0 is fully cooled, 100 is overheated.
/// The jetpack charge is simply what is left before 100.
/// </summary>
public class PlayerTemperature : MonoBehaviour, ITemperatureAffected
{
    public const float MaxTemperature = 100f;

    [SerializeField] private bool _DebugLogs = true;

    [Header("Heat")]
    [SerializeField, Range(0f, MaxTemperature), Tooltip("Temperature at the start and after a reset.")]
    private float _StartTemperature = 0f;
    [SerializeField, Tooltip("Heat gained per second outside of any zone.")]
    private float _AmbientHeatRate = 4f;
    [SerializeField, Tooltip("Time the player can survive at 100 before burning.")]
    private float _BurnDelay = 2.5f;

    [Header("States")]
    [SerializeField] private float _ColdEnter = 25f;
    [SerializeField] private float _ColdExit = 35f;
    [SerializeField] private float _HotEnter = 75f;
    [SerializeField] private float _HotExit = 65f;

    private readonly List<TemperatureZone> _ActiveZones = new List<TemperatureZone>();
    private float _CurrentTemperature;
    private float _BurnTimer;
    private bool _HasBurned;
    private TemperatureState _CurrentState = TemperatureState.Neutral;

    public float CurrentTemperature => _CurrentTemperature;
    public TemperatureState CurrentState => _CurrentState;
    public bool IsOverheated => _CurrentTemperature >= MaxTemperature;

    /// <summary>0 when safe, 1 when the player burns.</summary>
    public float BurnProgress => Mathf.Clamp01(_BurnTimer / _BurnDelay);

    /// <summary>Raised when the player becomes cold, neutral or hot.</summary>
    public event Action<TemperatureState> OnStateChanged;

    /// <summary>Raised with the new temperature (0 to 100) each time it changes.</summary>
    public event Action<float> OnTemperatureChanged;

    /// <summary>Raised once when the player stayed overheated for too long.</summary>
    public event Action OnBurned;

    private void Awake()
    {
        ResetTemperature();
    }

    private void Update()
    {
        AddHeat(GetHeatRate(GetDominantZone()) * Time.deltaTime);
        UpdateBurn();
    }

    /// <summary>
    /// Adds heat to the gauge. A negative amount cools the player down.
    /// </summary>
    public void AddHeat(float amount)
    {
        SetTemperature(_CurrentTemperature + amount);
    }

    /// <summary>
    /// Restores the starting temperature. Call it when the player respawns.
    /// </summary>
    public void ResetTemperature()
    {
        _BurnTimer = 0f;
        _HasBurned = false;
        SetTemperature(_StartTemperature);
    }

    /// <summary>
    /// Returns the heat gained per second in the given zone, or in the ambient air without one.
    /// </summary>
    private float GetHeatRate(TemperatureZone zone)
    {
        if (zone == null) return _AmbientHeatRate;

        switch (zone.ZoneType)
        {
            case TemperatureZoneType.Hot: return _AmbientHeatRate + zone.Rate;
            case TemperatureZoneType.Cold: return -zone.Rate;
            default: return _AmbientHeatRate;
        }
    }

    private void SetTemperature(float temperature)
    {
        temperature = Mathf.Clamp(temperature, 0f, MaxTemperature);

        if (temperature != _CurrentTemperature)
        {
            _CurrentTemperature = temperature;
            OnTemperatureChanged?.Invoke(_CurrentTemperature);
        }

        UpdateState();
    }

    /// <summary>
    /// Updates the state. Enter and exit thresholds differ so that it doesn't flicker.
    /// </summary>
    private void UpdateState()
    {
        TemperatureState nextState = TemperatureState.Neutral;

        if (_CurrentTemperature <= (_CurrentState == TemperatureState.Cold ? _ColdExit : _ColdEnter))
        {
            nextState = TemperatureState.Cold;
        }
        else if (_CurrentTemperature >= (_CurrentState == TemperatureState.Hot ? _HotExit : _HotEnter))
        {
            nextState = TemperatureState.Hot;
        }

        if (nextState == _CurrentState) return;

        TemperatureState previousState = _CurrentState;
        _CurrentState = nextState;
        OnStateChanged?.Invoke(_CurrentState);

        if (_DebugLogs)
        {
            Debug.Log($"[PlayerTemperature] State changed: {previousState} -> {_CurrentState} (Temp: {_CurrentTemperature:F1}°).", this);
        }
    }

    /// <summary>
    /// Counts down to burning while overheated. Cooling down cancels it.
    /// </summary>
    private void UpdateBurn()
    {
        if (!IsOverheated)
        {
            _BurnTimer = 0f;
            return;
        }

        if (_HasBurned) return;

        _BurnTimer += Time.deltaTime;
        if (_BurnTimer < _BurnDelay) return;

        _HasBurned = true;
        OnBurned?.Invoke();

        if (_DebugLogs) Debug.Log("[PlayerTemperature] Burned.", this);
    }

    /// <summary>
    /// Returns the active zone with the highest priority.
    /// </summary>
    private TemperatureZone GetDominantZone()
    {
        TemperatureZone dominantZone = null;

        _ActiveZones.RemoveAll(z => z == null || !z.isActiveAndEnabled);

        foreach (TemperatureZone zone in _ActiveZones)
        {
            if (dominantZone == null || zone.Priority >= dominantZone.Priority)
            {
                dominantZone = zone;
            }

        }

        return dominantZone;

    }
    /// <summary>
    /// Registers a zone when the player enters it.
    /// </summary>
    public void EnterZone(TemperatureZone zone)
    {
        if (zone != null && !_ActiveZones.Contains(zone))
        {
            _ActiveZones.Add(zone);
            if (_DebugLogs)
            {
                Debug.Log($"[PlayerTemperature] Entered {zone.ZoneType} zone '{zone.name}' (Priority {zone.Priority}, Rate {zone.Rate}).", zone);
            }
        }
    }

    /// <summary>
    /// Unregisters a zone when the player exits it.
    /// </summary>
    public void ExitZone(TemperatureZone zone)
    {
        if (zone != null && _ActiveZones.Contains(zone))
        {
            _ActiveZones.Remove(zone);
            if (_DebugLogs)
            {
                Debug.Log($"[PlayerTemperature] Exited {zone.ZoneType} zone '{zone.name}'.", zone);
            }
        }
    }

    /// <summary>
    /// Draws a temperature indicator and normalized temperature bar in the Scene view.
    /// </summary>
    private void OnDrawGizmos()
    {
        Vector3 indicatorPos = transform.position + Vector3.up * 2.2f;

        Gizmos.color = _CurrentState switch
        {
            TemperatureState.Cold => new Color(0.2f, 0.7f, 1f, 0.9f),
            TemperatureState.Hot => new Color(1f, 0.25f, 0.1f, 0.9f),
            _ => Color.white
        };
        Gizmos.DrawSphere(indicatorPos, 0.15f);

        // Draw the normalized temperature bar above the state indicator.
        float normalizedTemp = Mathf.Clamp01(_CurrentTemperature / MaxTemperature);
        Vector3 barOrigin = indicatorPos + Vector3.up * 0.28f + Vector3.left * 0.5f;
        Gizmos.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);
        Gizmos.DrawLine(barOrigin, barOrigin + Vector3.right);
        Gizmos.color = Color.Lerp(Color.cyan, Color.red, normalizedTemp);
        Gizmos.DrawLine(barOrigin, barOrigin + Vector3.right * normalizedTemp);
    }

}
