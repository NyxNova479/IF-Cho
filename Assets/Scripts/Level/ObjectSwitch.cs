using System;
using UnityEngine;

/// <summary>
/// Switch pressed by a pushable object. Stays on once pressed.
/// </summary>
public class ObjectSwitch : MonoBehaviour
{
    [SerializeField, Tooltip("Objects turned on by the switch.")]
    private GameObject[] _ToEnable;
    [SerializeField, Tooltip("Objects turned off by the switch.")]
    private GameObject[] _ToDisable;

    private bool _IsPressed;

    /// <summary>Raised the first time any switch is pressed.</summary>
    public static event Action OnPressed;

    private void OnTriggerEnter(Collider other)
    {
        if (_IsPressed || !other.TryGetComponent(out PushableObject _)) return;

        _IsPressed = true;
        foreach (GameObject target in _ToEnable) target.SetActive(true);
        foreach (GameObject target in _ToDisable) target.SetActive(false);
        OnPressed?.Invoke();
    }
}
