using UnityEngine;

/// <summary>
/// Turns an object on and off in a loop (steam jets, gusts of wind).
/// </summary>
public class TimedToggle : MonoBehaviour
{
    [SerializeField, Tooltip("Object turned on and off. Must not be this object.")]
    private GameObject _Target;
    [SerializeField, Tooltip("Time the object stays on.")]
    private float _OnTime = 1.6f;
    [SerializeField, Tooltip("Time the object stays off.")]
    private float _OffTime = 2.2f;
    [SerializeField, Tooltip("Shifts the loop, so that several objects don't all start together.")]
    private float _Offset;

    private void Update()
    {
        bool isOn = Mathf.Repeat(Time.timeSinceLevelLoad + _Offset, _OnTime + _OffTime) < _OnTime;
        if (_Target.activeSelf != isOn) _Target.SetActive(isOn);
    }
}
