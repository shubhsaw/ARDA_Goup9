// DragRotate.cs
using UnityEngine;

public class DragRotate : MonoBehaviour
{
    private float rotationSpeed = 0.2f;
    void Update()
    {
        if (Input.touchCount == 1)
        {
            Touch t = Input.GetTouch(0);
            if (t.phase == TouchPhase.Moved)
            {
                float deltaX = t.deltaPosition.x;
                transform.Rotate(0f, -deltaX * rotationSpeed, 0f, Space.World);
            }
        }
    }
}
