using Unity.VisualScripting;
using UnityEngine;
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    public float speed = 1;
    public float jumpSpeed = 15;
    public float jumpsLeft = 2;
    public bool jumpStop = false;

    public Collider2D groundSensor = null;
    public LayerMask groundLayer = 0;
    // Reference variable so Rigidbody is usable
    // Set it to null by default, no reference yet

    private Rigidbody2D physicsBody = null;






    private void Awake()
    {
        physicsBody = GetComponent<Rigidbody2D>();
    }

    public void MoveLeft()
    {
        // make a variable to hold velocity and get
        // velocity from the physics component
        Vector2 newVelocity = physicsBody.linearVelocity;
        // set our velocity to move in the -x (left) direction
        newVelocity.x = -speed;
        // update physics component's velocity to be the changed value
        physicsBody.linearVelocity = newVelocity;
    }

    public void MoveRight()
    {
        Vector2 newVelocity = physicsBody.linearVelocity;

        newVelocity.x = speed;
        physicsBody.linearVelocity = newVelocity;
    }

    public void Jump()
    {
        if (groundSensor.IsTouchingLayers(groundLayer))
        {
            jumpsLeft = 2;
        }

        if (jumpsLeft > 0)
        {
            jumpsLeft = jumpsLeft - 1;
            // make a variable to hold our velocity and get the
            // current velocity from the physics component
            Vector2 newVelocity = physicsBody.linearVelocity;
            // set velocity to move in the positive y direction
            newVelocity.y = jumpSpeed;
            // update our player's velocity to be the jumpSpeed
            physicsBody.linearVelocity = newVelocity;
        }

    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
{
        
}

    // Update is called once per frame
void Update()
{
        
}
}