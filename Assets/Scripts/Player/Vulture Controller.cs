using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VultureController : MonoBehaviour
{
    // Adjustable parameters
    public float moveSpeed = 5.0f; // Adjust this value to control movement speed
    public float jumpForce = 10.0f; // Force applied when jumping

    // Private variables
    private bool isMoving = false;
    private Animator animator;
    private Rigidbody2D rb; // Reference to the Rigidbody2D component
    private bool isFlying = false; // Flag to track if the bird is currently flying
    private Vector3 initialScale; // Initial scale of the vulture

    // Properties
    public bool IsMoving
    {
        get { return isMoving; }
        private set
        {
            isMoving = value;
            UpdateAnimator();
        }
    }

    // Start is called before the first frame update
    private void Start()
    {
        InitializeAnimator();
        InitializeRigidbody(); // Initialize Rigidbody2D component
        initialScale = transform.localScale; // Store the initial scale
    }

    // Update is called once per frame
    private void Update()
    {
        HandleMovementInput();
        HandleJumpInput();
    }

    // Initializes the Animator component
    private void InitializeAnimator()
    {
        animator = GetComponent<Animator>();
        if (animator == null)
        {
            Debug.LogError("Animator component not found!");
        }
    }

    // Initializes the Rigidbody2D component
    private void InitializeRigidbody()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            Debug.LogError("Rigidbody2D component not found!");
        }
    }

    // Handles player movement based on input
    private void HandleMovementInput()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        Vector2 velocity = rb.velocity;
        velocity.x = horizontalInput * moveSpeed;
        rb.velocity = velocity;

        if (horizontalInput != 0)
        {
            IsMoving = true;
            SetFacingDirection(horizontalInput);
        }
        else
        {
            IsMoving = false;
        }
    }

    // Handles player jump/fly based on input
    private void HandleJumpInput()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (!isFlying) // Start flying if not already flying
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                isFlying = true;
                IsMoving = true; // Activate isMoving animation when jumping
            }
            else // Add upward force to continue flying
            {
                rb.AddForce(Vector2.up * jumpForce);
            }
        }
        else if (Input.GetKeyUp(KeyCode.Space))
        {
            isFlying = false; // Stop flying when spacebar is released
        }
    }

    // Updates the animator parameter based on movement status
    private void UpdateAnimator()
    {
        if (animator != null)
        {
            animator.SetBool("isMoving", isMoving);
        }
    }

    // Sets the facing direction of the character
    private void SetFacingDirection(float horizontalInput)
    {
        // Check if the input is positive (moving right) or negative (moving left)
        if (horizontalInput > 0)
        {
            // Flip the sprite renderer if facing left (set to original scale)
            transform.localScale = initialScale;
        }
        else if (horizontalInput < 0)
        {
            // Flip the sprite renderer if facing right (flip horizontally)
            transform.localScale = new Vector3(-initialScale.x, initialScale.y, initialScale.z);
        }
    }
}
