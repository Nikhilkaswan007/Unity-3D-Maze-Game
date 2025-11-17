using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BallController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveForce = 10f;
    public float maxSpeed = 5f;
    
    private Rigidbody rb;
    private Vector3 movement;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
        // Set up physics properties for better ball movement
        rb.linearDamping = 0.5f;
        rb.angularDamping = 0.5f;
    }
    
    void Update()
    {
        // Get input
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        
        movement = new Vector3(horizontal, 0, vertical).normalized;
    }
    
    void FixedUpdate()
    {
        // Apply movement force
        if (movement.magnitude > 0.1f)
        {
            rb.AddForce(movement * moveForce);
            
            // Limit max speed
            if (rb.linearVelocity.magnitude > maxSpeed)
            {
                rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
            }
        }
    }
}