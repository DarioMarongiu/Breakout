using UnityEngine;
using UnityEngine.InputSystem;

public class Paddle : MonoBehaviour
{

    public Rigidbody2D rb2d;
    public Vector2 direction;
    public float speed = -5.0f;
    public InputActionReference movement;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        direction = movement.action.ReadValue<Vector2>();

    }

    private void FixedUpdate()
    {
        rb2d.AddForce(direction * speed);
    }
}
