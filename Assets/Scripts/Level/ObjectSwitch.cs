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

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out PushableObject _)) return;

        foreach (GameObject target in _ToEnable) target.SetActive(true);
        foreach (GameObject target in _ToDisable) target.SetActive(false);
    }
}
