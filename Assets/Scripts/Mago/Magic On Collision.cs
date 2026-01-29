using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MagicOnCollision : MonoBehaviour
{
    public GameObject actionObject; // Reference to the GameObject to enable
    //public GameObject fuegoObject;
    public Animator animator; // Reference to the Animator component
    public int gemsToCollect = 3; // Number of gems required to perform magic

    public GameObject fuegoPrefab; // Reference to the prefab

    private bool animaInsideCollider = false;
    private UIHandler uiHandler; // Reference to the UIHandler script
    private GreetOnCollision greetScript;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Anima"))
        {
            animaInsideCollider = true;
            // Get the UIHandler script from the Anima's parent object
            uiHandler = other.GetComponentInParent<UIHandler>();
            if (uiHandler != null && uiHandler.gemsCollected >= gemsToCollect)
            {
                // Enable the action object
                if (actionObject != null)
                {
                    actionObject.SetActive(true);
                }
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Anima"))
        {
            animaInsideCollider = false;
            // Disable the action object
            if (actionObject != null)
            {
                actionObject.SetActive(false);
            }
        }
    }

    private void Update()
    {
        if (animaInsideCollider && Input.GetKeyDown(KeyCode.G))
        {
            // Check if the player has enough gems
            if (uiHandler != null && uiHandler.gemsCollected >= gemsToCollect)
            {
                // Set the "Magic" trigger for the animator
                if (animator != null)
                {
                    animator.SetTrigger("Magic");
                }

                // Subtract gems from UIHandler
                uiHandler.SubtractGems(gemsToCollect);

                Instantiate(fuegoPrefab, transform.position, transform.rotation);

                //fuegoObject.SetActive(true); 
               //greetScript.GaveFire();

                uiHandler.SetHasFire();
            }
        }
    }
}
