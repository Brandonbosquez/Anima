using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public Transform pointA; // Point A where the enemy starts patrolling
    public Transform pointB; // Point B where the enemy ends patrolling
    public float movementSpeed = 5f; // Speed at which the enemy moves

    private Vector3 targetPosition; // The position the enemy is currently moving towards
    private SpriteRenderer spriteRenderer; // Reference to the sprite renderer component

    private void Start()
    {
        // Set the initial target position to point B
        targetPosition = pointB.position;

        // Get the reference to the SpriteRenderer component
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        // Move towards the target position
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, movementSpeed * Time.deltaTime);

        // Check if the enemy has reached the target position
        if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
        {
            // Toggle the target position between point A and point B
            targetPosition = (targetPosition == pointA.position) ? pointB.position : pointA.position;

            // Flip the sprite horizontally
            spriteRenderer.flipX = (targetPosition == pointB.position); // Changed condition here
        }
    }
}
