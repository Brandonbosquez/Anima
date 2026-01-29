using UnityEngine;

public class Interactions : MonoBehaviour
{
    // Reference to the player health script
    private PlayerHealth playerHealth;
    private UIHandler uiHandler;

    // Tag of the items
    public string gemTag = "Gem";
    public string spikeTag = "Spike";

    // New public bool for swimming
    public bool canSwim = false;

    // New private bool to track if player is in water
    private bool isInWater = false;

    private void Start()
    {
        // Get reference to the PlayerHealth script on the player object
        playerHealth = transform.parent.GetComponent<PlayerHealth>();
        // Reference to UI Handler
        uiHandler = transform.parent.GetComponent<UIHandler>();

        if (playerHealth == null)
        {
            Debug.LogError("PlayerHealth script not found on the player object.");
        }

        // Start the coroutine to apply damage over time while in water
        StartCoroutine(TakeDamageOverTime());
    }

    // Check for collisions
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the collided object has the specified tag
        if (other.CompareTag(gemTag))
        {
            uiHandler.UpdateGemsCollected();

            // Destroy the gem object
            Destroy(other.gameObject);
            Debug.Log("Gem collected: " + other.gameObject.name); // Debug log to check which gem is being collected
        }
        else if (other.CompareTag(spikeTag))
        {
            // Call the TakeDamage method of the player health script
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(5); // Assuming the spike deals 5 damage
            }
        }
        else if (other.CompareTag("Enemy"))
        {
            // Call the TakeDamage method of the player health script
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(1); // Enemy 1 damage

            }
        }
        else if (other.CompareTag("Water"))
        {
            // Get the Controller script attached to the same object
            Controller controller = GetComponent<Controller>();

            // Check if the player can't swim
            if (!canSwim)
            {
                // Call the TakeDamage method of the player health script
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(1); // Assuming the water deals 1 damage immediately
                }
                isInWater = true; // Player is in water
            }
            else
            {
                controller.canSwim = canSwim; // Toggle canSwim
              //canSwim = !canSwim; // Toggle canSwim
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Water"))
        {
            // Get the Controller script attached to the same object
            Controller controller = GetComponent<Controller>();
            isInWater = false; // Player is no longer in water
controller.canSwim = !canSwim; // Toggle canSwim
        }
    }

    private System.Collections.IEnumerator TakeDamageOverTime()
    {
        // Damage over time loop
        while (true)
        {
            yield return new WaitForSeconds(1f); // Wait for 1 second
            // Check if the player is in water and apply damage
            if (isInWater && playerHealth != null)
            {
                playerHealth.TakeDamage(1); // Assuming the water deals 1 damage every second
            }
        }
    }
}




