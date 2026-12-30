using UnityEngine;


public class TemperatureZone : MonoBehaviour
{

    [SerializeField] private TemperatureZoneType _ZoneType;
    [SerializeField, Tooltip("Heat removed (Cold) or added (Hot) per second. Unused by Ambient zones.")]
    private float _Rate = 40f;
    [SerializeField] private int _Priority = 1;

    public TemperatureZoneType ZoneType => _ZoneType;
    public float Rate => _Rate;
    public int Priority => _Priority;


    private void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent(out ITemperatureAffected target)) target.EnterZone(this);
    }
    private void OnTriggerExit(Collider other)
    {
        if(other.TryGetComponent(out ITemperatureAffected target)) target.ExitZone(this);
    }

}
