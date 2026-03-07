using UnityEngine;

public class RailRunner : MonoBehaviour
{
    public RailPath rail;

    [Header("Speed")]
    public float baseSpeed = 35f;
    public float currentSpeed = 35f;
    public float speedLerp = 6f;

    [Header("Turning")]
    public float turnSpeed = 5f;

    int segment = 0;
    float targetSpeed;

    void Start()
    {
        if (rail == null || rail.Count < 2)
        {
            Debug.LogError("RailRunner needs a RailPath with 2+ waypoints.");
            enabled = false;
            return;
        }

        transform.position = rail.Get(0).position;
        transform.forward = (rail.Get(1).position - rail.Get(0).position).normalized;
        segment = 0;

        currentSpeed = baseSpeed;
        targetSpeed = baseSpeed;
    }

    void Update()
    {
        if (segment >= rail.Count - 1) return;

        // Smooth speed toward target
        currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, speedLerp * Time.deltaTime);

        var b = rail.Get(segment + 1).position;

        // Move toward next waypoint using currentSpeed
        transform.position = Vector3.MoveTowards(transform.position, b, currentSpeed * Time.deltaTime);

        // Smoothly rotate to face next waypoint
        var desiredForward = (b - transform.position).normalized;
        if (desiredForward.sqrMagnitude > 0.0001f)
        {
            var desiredRot = Quaternion.LookRotation(desiredForward, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, turnSpeed * Time.deltaTime);
        }

        // Advance segment when close
        if (Vector3.Distance(transform.position, b) < 0.2f)
            segment++;
    }

    // Call this from the player controller
    public void SetTargetSpeed(float newTargetSpeed)
    {
        targetSpeed = Mathf.Max(0f, newTargetSpeed);
    }

    public float GetBaseSpeed() => baseSpeed;
}