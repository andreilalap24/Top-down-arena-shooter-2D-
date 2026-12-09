using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 12, -8);
    public float smoothSpeed = 8f;

    [Header("Cinematic follow")]
    [Tooltip("Gently frames the space in front of the player's movement direction.")]
    public bool useLookAhead = true;
    [Min(0f)] public float lookAheadTime = 0.12f;
    [Min(0f)] public float maxLookAheadDistance = 0.85f;
    [Min(0f)] public float lookAheadSmoothSpeed = 5f;

    Vector3 previousTargetPosition;
    Vector3 lookAheadOffset;
    Transform trackedTarget;
    bool hasPreviousTargetPosition;

    void LateUpdate()
    {
        if (target == null)
        {
            trackedTarget = null;
            hasPreviousTargetPosition = false;
            lookAheadOffset = Vector3.zero;
            return;
        }

        float deltaTime = Mathf.Max(Time.deltaTime, 0.0001f);

        // Reset tracking when the target is assigned or changed, preventing a
        // large camera jump after a respawn or target swap.
        if (!hasPreviousTargetPosition || trackedTarget != target)
        {
            trackedTarget = target;
            previousTargetPosition = target.position;
            lookAheadOffset = Vector3.zero;
            hasPreviousTargetPosition = true;
        }

        if (useLookAhead)
        {
            Vector3 movement = target.position - previousTargetPosition;
            movement.y = 0f;
            Vector3 targetVelocity = movement / deltaTime;
            Vector3 desiredLookAhead = Vector3.ClampMagnitude(
                targetVelocity * Mathf.Max(0f, lookAheadTime),
                Mathf.Max(0f, maxLookAheadDistance));

            float lookAheadBlend = 1f - Mathf.Exp(-Mathf.Max(0f, lookAheadSmoothSpeed) * deltaTime);
            lookAheadOffset = Vector3.Lerp(lookAheadOffset, desiredLookAhead, lookAheadBlend);
        }
        else
        {
            lookAheadOffset = Vector3.zero;
        }

        previousTargetPosition = target.position;

        Vector3 desiredPosition = target.position + offset + lookAheadOffset;
        float followBlend = 1f - Mathf.Exp(-Mathf.Max(0f, smoothSpeed) * deltaTime);
        transform.position = Vector3.Lerp(transform.position, desiredPosition, followBlend);
    }
}
