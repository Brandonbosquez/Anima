using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public PlayerHealth playerHealth; // Reference to the player's health script
    public ParallaxBackground parallaxBackground; // Reference to the ParallaxBackground script



    private void Update()
    {
        // Check if player's health has reached zero
        if (playerHealth != null && playerHealth.currentHealth <= 0)
        {

            // Destroy the ParallaxBackground object if it exists
            if (parallaxBackground != null)
            {
                Destroy(parallaxBackground.gameObject);
            }

            // Reload the current scene
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}


