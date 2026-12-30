using UnityEngine;

public interface ITemperatureAffected
{

    void EnterZone(TemperatureZone zone);
    void ExitZone(TemperatureZone zone);

}
