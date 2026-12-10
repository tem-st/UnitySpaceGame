using UnityEngine;
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    public float speed = 1;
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


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
{
        
}

    // Update is called once per frame
void Update()
{
        
}
}