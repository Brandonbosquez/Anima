using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class GreetOnCollision : MonoBehaviour
{
    public GameObject greetingObject; // Reference to the GameObject to enable
    public GameObject instructionObject;

    public Animator animator; // Reference to the Animator component
    private bool animaInsideCollider = false;
    public bool gaveFire = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Anima"))
        {
            animaInsideCollider = true;
            // Enable the greeting object
            if (greetingObject != null ) 
            {
                if (!gaveFire)
                { 
                    greetingObject.SetActive(true);
                }
            }

            // Set the "Greet" trigger for the animator
            if (animator != null)
            {
                animator.SetTrigger("Greet");
            }

            // Start coroutine to disable greeting object and reset trigger after 1 second
            StartCoroutine(ResetGreeting());
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Anima"))
        {
            animaInsideCollider = false;
            // Disable the greeting object
            if (greetingObject != null)
            {
                greetingObject.SetActive(false);
            }

            // Reset the "Greet" trigger for the animator
            /*
            if (animator != null)
            {
                animator.ResetTrigger("Greet");
            }
            */
        }
    }

    private IEnumerator ResetGreeting()
    {
        // Wait for 1 second
        yield return new WaitForSeconds(1f);

        // Check if "Anima" is still inside the collider
        if (!animaInsideCollider)
        {
            // Disable the greeting object
            if (greetingObject != null)
            {
                greetingObject.SetActive(false);
            }

            // Reset the "Greet" trigger for the animator
            if (animator != null)
            {
                animator.ResetTrigger("Greet");
            }
        }
    }

    public void GaveFire()
    {
        gaveFire = true;
        greetingObject = instructionObject;
    }
}
