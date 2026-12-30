using UnityEngine;
using UnityEngine.UIElements;

public static class PhMotor
{
    // This will be the physic motor used for the game espacially when a Kinematic RigidBody is used
    // This must implement these function:
    //  - A function applying gravity
    //  - A float returning the jumpVelocity
    //  - A boolean checking the contact with the ground
    //  - A boolean checking the collision

    public const float DefaultGravity = -25f;
    private const float GroundedStickVelocity = -2f;
    private const float DefaultMaxFallSpeed = -35f;

    /// <summary>
    /// Applies gravity to an entity each frame or physics step.
    /// </summary>
    public static void ApplyGravity(
        IGravityAffected entity,
        float deltaTime,
        float gravityMultiplier = 1f,
        float gravity = DefaultGravity,
        float maxFallSpeed = DefaultMaxFallSpeed)
    {
        if (entity.IsGrounded && entity.VerticalVelocity < 0f)
        {
            entity.VerticalVelocity = GroundedStickVelocity;
            return;
        }

        float nextVelocity = entity.VerticalVelocity + gravity * gravityMultiplier * deltaTime;
        entity.VerticalVelocity = Mathf.Max(nextVelocity, maxFallSpeed);
    }

    /// <summary>
    /// Computes the initial upward velocity required to reach a given jump height.
    /// </summary>
    public static float GetJumpVelocity(float jumpHeight, float gravity = DefaultGravity)
    {
        if (jumpHeight <= 0f) return 0f;
        return Mathf.Sqrt(2f * jumpHeight * Mathf.Abs(gravity));
    }

    /// <summary>
    /// Casts a sphere downward to detect ground contact for kinematic entities.
    /// </summary>
    public static bool CheckGround(Vector3 origin, float radius, float distance, LayerMask mask)
    {
        return Physics.SphereCast(
            origin,
            radius,
            Vector3.down,
            out _,
            distance,
            mask,
            QueryTriggerInteraction.Ignore);
    }

    /// <summary>
    /// Casts a sphere in a given direction to detect collisions for kinematic entities.
    /// </summary>
    public static bool CheckCollision(
        Vector3 origin,
        float radius,
        Vector3 direction,
        float distance,
        LayerMask mask,
        out RaycastHit hit)
    {
        return Physics.SphereCast(
            origin,
            radius,
            direction,
            out hit,
            distance,
            mask,
            QueryTriggerInteraction.Ignore);
    }




}
