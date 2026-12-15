using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerController1 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float speed = 30f;
    public float turnSpeed;

    public InputAction moveAction;
    public Vector2 moveInput;
    void Start()
    {
        moveAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        moveInput = moveAction.ReadValue<Vector2>();
        // Move the bus forward
        transform.Translate(Vector3.forward * Time.deltaTime * speed * 
     moveInput.y);
        transform.Translate(Vector3.right * Time.deltaTime * turnSpeed * 
     moveInput.x);
    }
}
