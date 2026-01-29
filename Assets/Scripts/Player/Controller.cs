using UnityEngine;

public class Controller : MonoBehaviour
{
    // Adjustable parameters
    public float moveSpeed = 5.0f; // Adjust this value to control movement speed
    public float jumpForce = 5.0f; // Adjust this value to control jump force

    // Private variables
    private bool isMoving = false;

    // Anima abilities
    public bool canFly = false;
    public bool canSwim = false;
    public bool canJump = false;// Flag to track if the player can jump

    private Animator animator;
    private SpriteRenderer spriteRenderer; // Reference to the sprite renderer component
    private Rigidbody2D rb; // Reference to the Rigidbody2D component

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

    // Flag to check if the player can transform
    public bool canTransform = true;

    // Check for collisions with restricted areas
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Restriction"))
        {
            Debug.Log("Cannot transform here due to collision with a restriction object.");
            canTransform = false; // Disable transformation if colliding with a restriction object
        }
    }

    // Reset canTransform when exiting a restricted area
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Restriction"))
        {
            Debug.Log("Exited restriction area, can transform again.");
            canTransform = true; // Allow transformation when no longer colliding with a restriction object
        }
    }


    // Start is called before the first frame update
    private void Start()
    {
        InitializeAnimator();
        InitializeSpriteRenderer(); // Initialize sprite renderer component
        InitializeRigidbody(); // Initialize Rigidbody2D component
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

    // Initializes the SpriteRenderer component
    private void InitializeSpriteRenderer()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            Debug.LogError("SpriteRenderer component not found!");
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


    // Handles player jump based on input
    private void HandleJumpInput()
    {
        if (Input.GetKeyDown(KeyCode.Space) && canJump)
        {
            animator.SetTrigger("Jump");
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            if (!canFly && !canSwim)
            {
                
                canJump = false; // Prevents double jumps if flying is disabled
                
            }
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
            spriteRenderer.flipX = false;
        }
        else if (horizontalInput < 0)
        {
            // Flip the sprite renderer if facing right (flip horizontally)
            spriteRenderer.flipX = true;
        }
    }

    // Check if the character is grounded
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            canJump = true; // Allow jumping when landing on the ground
        }
    }
}