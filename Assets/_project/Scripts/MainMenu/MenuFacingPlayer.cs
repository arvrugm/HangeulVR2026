using UnityEngine;

public class MenuFacingPlayer : MonoBehaviour
{
    [Header("References")]
    public Transform cameraTransform;   // drag Main Camera here
    public GameObject mainCanvas;
    public GameObject settingsCanvas;
    public GameObject chapterCanvas;

    [Header("Settings")]
    public float distanceFromPlayer = 2.0f;
    public float heightOffset = 0.0f;
    public float followSpeed = 5f;

    void Start()
    {
        // snap to position immediately on start
        SnapToPlayer();
    }

    void LateUpdate()
    {
        // smoothly follow player head rotation
        // only updates horizontal — no vertical tilt
        Vector3 forward = cameraTransform.forward;
        forward.y = 0f;
        if (forward.sqrMagnitude < 0.001f) return;
        forward.Normalize();

        Vector3 targetPos = cameraTransform.position
                          + forward * distanceFromPlayer
                          + Vector3.up * heightOffset;

        Quaternion targetRot = Quaternion.LookRotation(forward);

        transform.position = Vector3.Lerp(
            transform.position, targetPos,
            Time.deltaTime * followSpeed);

        transform.rotation = Quaternion.Slerp(
            transform.rotation, targetRot,
            Time.deltaTime * followSpeed);
    }

    void SnapToPlayer()
    {
        if (cameraTransform == null) return;

        Vector3 forward = cameraTransform.forward;
        forward.y = 0f;
        if (forward.sqrMagnitude < 0.001f)
            forward = Vector3.forward;
        forward.Normalize();

        transform.position = cameraTransform.position
                           + forward * distanceFromPlayer
                           + Vector3.up * heightOffset;

        transform.rotation = Quaternion.LookRotation(forward);
    }
}