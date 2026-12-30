using UnityEngine;


/// <summary>
/// Applies a temperature effect to objects entering this trigger zone.
/// </summary>
public class TemperatureZone : MonoBehaviour
{
    [Header("Temperature Zone")]
    [SerializeField, Tooltip("Temperature applied by this zone.")]
    private TemperatureZoneType _ZoneType;
    [SerializeField, Tooltip("Heat removed (Cold) or added (Hot) per second. Unused by Ambient zones.")]
    private float _Rate = 40f;
    [SerializeField, Tooltip("Higher-priority zones take precedence when multiple zones overlap.")]
    private int _Priority = 1;

    public TemperatureZoneType ZoneType => _ZoneType;
    public float Rate => _Rate;
    public int Priority => _Priority;

    /// <summary>
    /// Checks that the zone has a trigger collider.
    /// </summary>
    private void Awake()
    {
        if (TryGetComponent(out Collider col) && !col.isTrigger)
        {
            Debug.LogWarning($"[TemperatureZone] Collider on '{name}' should have IsTrigger enabled.", this);
        }
    }

    /// <summary>
    /// Notifies affected objects when they enter the zone.
    /// </summary>
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out ITemperatureAffected target)) target.EnterZone(this);
    }

    /// <summary>
    /// Notifies affected objects when they leave the zone.
    /// </summary>
    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out ITemperatureAffected target)) target.ExitZone(this);
    }

    /// <summary>
    /// Draws the zone collider in the Scene view using a color matching its type.
    /// </summary>
    private void OnDrawGizmos()
    {
        Collider col = GetComponent<Collider>();
        if (col == null) return;

        Color fillColor = GetZoneColor(0.2f);
        Color wireColor = GetZoneColor(0.85f);

        Matrix4x4 previousMatrix = Gizmos.matrix;
        Gizmos.matrix = transform.localToWorldMatrix;

        if (col is BoxCollider box)
        {
            Gizmos.color = fillColor;
            Gizmos.DrawCube(box.center, box.size);
            Gizmos.color = wireColor;
            Gizmos.DrawWireCube(box.center, box.size);
        }
        else if (col is SphereCollider sphere)
        {
            Gizmos.color = fillColor;
            Gizmos.DrawSphere(sphere.center, sphere.radius);
            Gizmos.color = wireColor;
            Gizmos.DrawWireSphere(sphere.center, sphere.radius);
        }

        Gizmos.matrix = previousMatrix;
    }

    /// <summary>
    /// Returns the gizmo color associated with the zone type.
    /// </summary>
    private Color GetZoneColor(float alpha)
    {
        return _ZoneType switch
        {
            TemperatureZoneType.Hot => new Color(1f, 0.25f, 0.1f, alpha),
            TemperatureZoneType.Cold => new Color(0.2f, 0.7f, 1f, alpha),
            _ => new Color(0.7f, 0.7f, 0.7f, alpha)
        };
    }

}
