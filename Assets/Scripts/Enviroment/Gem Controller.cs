using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GemController : MonoBehaviour
{
    // Tag of the object to check for collision
    public string targetTag = "Anima";

    // Update is called once per frame
    void Update()
    {

    }

    // Check for collisions
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the collided object has the specified tag
        if (other.CompareTag(targetTag))
        {
            // Destroy the gem object
            Destroy(gameObject);
        }
    }
}
