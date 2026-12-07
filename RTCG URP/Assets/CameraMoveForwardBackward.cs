using UnityEngine;

public class CameraMoveForwardBackward : MonoBehaviour
{
    // Speed of the camera movement
    public float moveSpeed = 5f;

    void Update()
    {
        // Get input from the vertical axis (W/S or Up/Down arrows)
        float moveInput = Input.GetAxis("Vertical");

        // Move the camera along its local Z-axis (front and back)
        transform.Translate(Vector3.forward * moveInput * moveSpeed * Time.deltaTime);
    }
}