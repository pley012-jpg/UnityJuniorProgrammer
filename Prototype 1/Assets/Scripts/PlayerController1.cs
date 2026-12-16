using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController1 : MonoBehaviour
{
    // Movement tuning values, editable in the Inspector.
    public float speed = 10f;
    public float turnSpeed = 100f;

    // Input action used to read movement input from the Input System.
    public InputAction moveAction;

    // Current movement input.
    // The x value controls turning, and the y value controls forward movement.
    public Vector2 moveInput;

    // Called once when the object is initialized.
    void Start()
    {
        // Enable the movement action so it can receive input.
        moveAction.Enable();
    }

    // Called once per frame.
    void Update()
    {
        // Read the current 2D movement input.
        moveInput = moveAction.ReadValue<Vector2>();

        // Move the object forward or backward using the y-axis input.
        transform.Translate(
            Vector3.forward * Time.deltaTime * speed * moveInput.y);

        // Rotate the object left or right using the x-axis input.
        transform.Rotate(
            Vector3.up * Time.deltaTime * turnSpeed * moveInput.x);
    }
}
