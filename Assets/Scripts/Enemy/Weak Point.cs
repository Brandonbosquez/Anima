using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeakPoint : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the collider is tagged as "Stomper"
        if (other.CompareTag("Stomper"))
        {
            // Destroy the enemy and its parent objects
            Destroy(transform.parent.gameObject); // Destroy the parent
            if (transform.parent.parent != null)
            {
                Destroy(transform.parent.parent.gameObject); // Destroy the grandparent
            }
        }
    }
}

