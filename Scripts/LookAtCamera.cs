// LookAtCamera.cs
using UnityEngine;

public class LookAtCamera : MonoBehaviour
{
    Camera mainCam;
    void Start() => mainCam = Camera.main;
    void LateUpdate()
    {
        if (mainCam == null) return;
        transform.LookAt(mainCam.transform);
        transform.Rotate(0,180f,0); // if text is backward
    }
}
