using UnityEngine;

/// <summary>
/// Spins an object on itself (fan blades).
/// </summary>
public class Spin : MonoBehaviour
{
    [SerializeField, Tooltip("Degrees per second on each axis.")]
    private Vector3 _Speed = new Vector3(720f, 0f, 0f);

    private void Update()
    {
        transform.Rotate(_Speed * Time.deltaTime);
    }
}
