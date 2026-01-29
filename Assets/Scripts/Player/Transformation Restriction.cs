using UnityEngine;

public class TransformationRestriction : MonoBehaviour
{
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
}

