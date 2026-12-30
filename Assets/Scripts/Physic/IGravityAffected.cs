using UnityEngine;

public interface IGravityAffected
{
    // This interface will be applied on all entities affected by gravity

    float VerticalVelocity { get; set; }
    bool IsGrounded { get; }
}
