using UnityEngine;

/// <summary>
/// Defines an object that can be affected by temperature zones.
/// </summary>
public interface ITemperatureAffected
{
    /// <summary>
    /// Notifies the object that it has entered a temperature zone.
    /// </summary>
    void EnterZone(TemperatureZone zone);

    /// <summary>
    /// Notifies the object that it has exited a temperature zone.
    /// </summary>
    void ExitZone(TemperatureZone zone);
}
