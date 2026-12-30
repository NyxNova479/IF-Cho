using UnityEngine;

/// <summary>
/// Lets the player push Rigidbodies by walking into them. A CharacterController doesn't do it on its own.
/// </summary>
public class PlayerPush : MonoBehaviour
{
    [SerializeField, Tooltip("Speed given to the pushed object.")]
    private float _PushSpeed = 2.5f;

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody body = hit.rigidbody;
        if (body == null || body.isKinematic) return;

        // Ignores objects the player is standing on.
        if (hit.moveDirection.y < -0.3f) return;

        Vector3 push = new Vector3(hit.moveDirection.x, 0f, hit.moveDirection.z) * _PushSpeed;
        push.y = body.linearVelocity.y;
        body.linearVelocity = push;
    }
}
