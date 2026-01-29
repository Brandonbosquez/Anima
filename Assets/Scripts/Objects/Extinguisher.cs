using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Extinguisher : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the collided object is tagged as "Fuego"
        if (other.CompareTag("Fuego"))
        {
            // Destroy the collided object
            Destroy(other.gameObject);
        }
    }
}
