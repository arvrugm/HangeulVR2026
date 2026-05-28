// TutorialCanvasFollower.cs
using UnityEngine;

public class TutorialCanvasFollower : MonoBehaviour
{
    public Transform cameraTransform;
    public float distance = 2f;
    public float heightOffset = 0f;
    public float followSpeed = 5f;

    void LateUpdate()
    {
        if (cameraTransform == null) return;

        Vector3 forward = cameraTransform.forward;
        forward.y = 0f;
        if (forward.sqrMagnitude < 0.001f) forward = Vector3.forward;
        forward.Normalize();

        Vector3 targetPos = cameraTransform.position
                          + forward * distance
                          + Vector3.up * heightOffset;

        transform.position = Vector3.Lerp(
            transform.position, targetPos,
            Time.deltaTime * followSpeed);

        transform.rotation = Quaternion.LookRotation(forward);
    }
}