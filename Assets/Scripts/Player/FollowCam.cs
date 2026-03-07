using UnityEngine;

public class FollowCam : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 3f, -10f);
    public float posLerp = 8f;
    public float rotLerp = 8f;

    void LateUpdate()
    {
        if (!target) return;

        Vector3 desired = target.TransformPoint(offset);
        transform.position = Vector3.Lerp(transform.position, desired, posLerp * Time.deltaTime);

        Quaternion desiredRot = Quaternion.LookRotation(target.forward, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, rotLerp * Time.deltaTime);
    }
}
