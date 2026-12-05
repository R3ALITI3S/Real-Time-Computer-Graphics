using UnityEngine;
using UnityEngine.InputSystem;

public class CameraMovement : MonoBehaviour
{
    public float rotationSpeed = 100f;

    void Update()
    {
        float horizontal = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.leftArrowKey.isPressed)
                horizontal = -1f;

            if (Keyboard.current.rightArrowKey.isPressed)
                horizontal = 1f;
        }

        transform.Rotate(
            Vector3.up * horizontal * rotationSpeed * Time.deltaTime
        );
    }
}
