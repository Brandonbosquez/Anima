using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MedusaAttack : MonoBehaviour
{
    public Animator animator; // Reference to the Animator component

    private void Start()
    {
        animator = GetComponent<Animator>(); // Get the Animator component attached to the same GameObject
    }

    // Called when this object starts colliding with another collider
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the collided object has the "Anima" tag
        if (other.CompareTag("Anima"))
        {
            // Set the "Attacking" parameter of the Animator to true
            animator.SetBool("Attacking", true);
        }
    }

    // Called when this object stops colliding with another collider
    private void OnTriggerExit2D(Collider2D other)
    {
        // Check if the collided object has the "Anima" tag
        if (other.CompareTag("Anima"))
        {
            // Set the "Attacking" parameter of the Animator to false
            animator.SetBool("Attacking", false);
        }
    }
}
