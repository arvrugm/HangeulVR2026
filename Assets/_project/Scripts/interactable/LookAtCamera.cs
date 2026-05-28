// LookAtCamera.cs
using UnityEngine;

public class LookAtCamera : MonoBehaviour
{
    Transform _cam;

    void Start()
    {
        _cam = Camera.main.transform;
    }

    void LateUpdate()
    {
        transform.rotation = Quaternion.LookRotation(
            transform.position - _cam.position);
    }
}