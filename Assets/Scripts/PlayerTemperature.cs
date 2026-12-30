using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using System;

public class PlayerTemperature : MonoBehaviour, ITemperatureAffected
{

    float _CurrentTemperature = 50f;



    [SerializeField] float _AmbientReturnRate = 10f;


    [SerializeField] float _ColdEnter = 25f;
    [SerializeField] float _ColdExit = 35f;
    [SerializeField] float _HotEnter = 75f;
    [SerializeField] float _HotExit = 65f;

  
    List<TemperatureZone> _ActiveZones = new List<TemperatureZone>();


    TemperatureState _CurrentState = TemperatureState.Neutral;



    public event Action<TemperatureState> OnStateChanged;


    public event Action<float> OnTemperatureChanged;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void UpdateTemperature(TemperatureZone dominantZone)
    {



    }


    private TemperatureZone GetDominantZone()
    {
        TemperatureZone dominantZone = null;

        _ActiveZones.RemoveAll(z => z == null || !z.isActiveAndEnabled);

        foreach(TemperatureZone zone in _ActiveZones)
        {
            if (dominantZone == null || zone.Priority >= dominantZone.Priority)
            {
                dominantZone = zone;
            }

        }

        return dominantZone;

    }
    public void EnterZone(TemperatureZone zone)
    {
        if (zone != null && !_ActiveZones.Contains(zone)) _ActiveZones.Add(zone);
    }

    public void ExitZone(TemperatureZone zone)
    {
        if (zone != null && _ActiveZones.Contains(zone)) _ActiveZones.Remove(zone);
    }

}
