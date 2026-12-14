using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerController1 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    public float speed = 30f;
    public float turnSpeed;
    public InputAction moveAction;
    void Update()
    {
        // Move the bus forward
        transform.Translate(Vector3.forward * Time.deltaTime * speed);
        transform.Translate(Vector3.right * Time.deltaTime * turnSpeed);
    }
}
