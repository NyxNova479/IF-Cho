using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerTemperature : MonoBehaviour, ITemperatureAffected
{
    [SerializeField] private bool _DebugLogs = true;

    float _CurrentTemperature = 50f;



    [SerializeField] float _AmbientReturnRate = 10f;


    [SerializeField] float _ColdEnter = 25f;
    [SerializeField] float _ColdExit = 35f;
    [SerializeField] float _HotEnter = 75f;
    [SerializeField] float _HotExit = 65f;

  
    List<TemperatureZone> _ActiveZones = new List<TemperatureZone>();


    TemperatureState _CurrentState = TemperatureState.Neutral;

    public float CurrentTemperature => _CurrentTemperature;
    public TemperatureState CurrentState => _CurrentState;



    public event Action<TemperatureState> OnStateChanged;


    public event Action<float> OnTemperatureChanged;



    /// <summary>
    /// Updates the temperature and evaluates the resulting temperature state.
    /// </summary>
    void Update()
    {


        UpdateTemperature(GetDominantZone());
        EvaluateState();

        
    }

    /// <summary>
    /// Moves the current temperature towards the target value of the dominant zone.
    /// </summary>
    private void UpdateTemperature(TemperatureZone dominantZone)
    {
        float targetTemp = 50f;
        float rate = _AmbientReturnRate;

        if (dominantZone != null)
        {
            rate = dominantZone.Rate;

            switch (dominantZone.ZoneType)
            {
                case TemperatureZoneType.Hot:
                    targetTemp = 100f;
                    break;
                case TemperatureZoneType.Cold:
                    targetTemp = 0f;
                    break;
                case TemperatureZoneType.Ambient:
                    targetTemp = 50f;
                    break;
            }
        }

        float previousTemp = _CurrentTemperature;
        _CurrentTemperature = Mathf.MoveTowards(_CurrentTemperature, targetTemp, rate * Time.deltaTime);

        if (!Mathf.Approximately(previousTemp, _CurrentTemperature))
        {
            OnTemperatureChanged?.Invoke(_CurrentTemperature);
        }
    }

    /// <summary>
    /// Updates the temperature state using separate enter and exit thresholds.
    /// </summary>
    private void EvaluateState()
    {
        TemperatureState nextState = _CurrentState;

        switch (_CurrentState)
        {
            case TemperatureState.Neutral:
                if (_CurrentTemperature <= _ColdEnter)
                {
                    nextState = TemperatureState.Soft;
                }
                else if (_CurrentTemperature >= _HotEnter)
                {
                    nextState = TemperatureState.Hard;
                }
                break;

            case TemperatureState.Soft:
                if (_CurrentTemperature >= _ColdExit)
                {
                    nextState = TemperatureState.Neutral;
                }
                break;

            case TemperatureState.Hard:
                if (_CurrentTemperature <= _HotExit)
                {
                    nextState = TemperatureState.Neutral;
                }
                break;
        }

        if (nextState != _CurrentState)
        {
            TemperatureState previousState = _CurrentState;
            _CurrentState = nextState;
            OnStateChanged?.Invoke(_CurrentState);

            if (_DebugLogs)
            {
                Debug.Log($"[PlayerTemperature] State changed: {previousState} -> {_CurrentState} (Temp: {_CurrentTemperature:F1}°).", this);
            }
        }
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
            TemperatureState.Soft => new Color(0.2f, 0.7f, 1f, 0.9f),
            TemperatureState.Hard => new Color(1f, 0.25f, 0.1f, 0.9f),
            _ => Color.white
        };
        Gizmos.DrawSphere(indicatorPos, 0.15f);

        // Draw the normalized temperature bar above the state indicator.
        float normalizedTemp = Mathf.Clamp01(_CurrentTemperature / 100f);
        Vector3 barOrigin = indicatorPos + Vector3.up * 0.28f + Vector3.left * 0.5f;
        Gizmos.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);
        Gizmos.DrawLine(barOrigin, barOrigin + Vector3.right);
        Gizmos.color = Color.Lerp(Color.cyan, Color.red, normalizedTemp);
        Gizmos.DrawLine(barOrigin, barOrigin + Vector3.right * normalizedTemp);
    }

}
