using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParallaxEffect : MonoBehaviour
{
    public GameObject playerTracker; // Reference to the PlayerTracker GameObject
    public float parallaxSpeed = 0.5f; // Parallax speed multiplier

    private Vector3 previousPlayerPosition; // Previous position of the player

    private void Start()
    {
        // Initialize previousPlayerPosition with the initial player position
        if (playerTracker != null)
        {
            previousPlayerPosition = playerTracker.transform.position;
        }
    }

    private void Update()
    {
        if (playerTracker != null)
        {
            // Calculate the distance moved by the player since the last frame
            Vector3 playerMovement = playerTracker.transform.position - previousPlayerPosition;

            // Calculate the parallax movement based on the player movement
            Vector3 parallaxMovement = new Vector3(playerMovement.x * parallaxSpeed, playerMovement.y * parallaxSpeed, 0f);

            // Apply the parallax movement to the background
            transform.position += parallaxMovement;

            // Update the previous player position
            previousPlayerPosition = playerTracker.transform.position;
        }
    }
}
