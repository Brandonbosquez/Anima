using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Altar : MonoBehaviour
{
    public GameObject questMessage; // Reference to the quest message object
    public GameObject actionMessage; // Reference to the action message object
    public GameObject altarPoint;
    public GameObject fuegoObject;
    public GameObject portalObject; // End of game portal -- Pasa a otro nivel nuevo y eso

    public GameObject extinguisher;
    public GameObject fuegoPrefab; // Reference to the fuego prefab
    public GameObject animaScreen; // referencia al screen de achievement

    public bool animaHere = false; // Boolean to track if an object tagged as "Anima" is present
    private UIHandler uiHandler; // Reference to the UIHandler script
    private FormHandler formHandler;

    public int animaUnlocked = 0;
    public bool playerHasFire;
    public bool turnedOn = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!turnedOn && other.CompareTag("Anima"))
        {
            animaHere = true; // Set animaHere to true when an "Anima" object enters the collider

            uiHandler = other.GetComponentInParent<UIHandler>(); // Get the UIHandler script from the Anima's parent object

            // Get the FormHandler script from the parent object
            formHandler = other.GetComponentInParent<FormHandler>();

            playerHasFire = uiHandler.hasFire;

            if (uiHandler != null)
            {
                if (!uiHandler.hasFire)
                {
                    if (questMessage != null)
                        questMessage.SetActive(true);

                    if (actionMessage != null)
                        actionMessage.SetActive(false);
                }
                else
                {
                    if (questMessage != null)
                        questMessage.SetActive(false);

                    if (actionMessage != null)
                        actionMessage.SetActive(true);
                }
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Anima"))
        {
            animaHere = false; // Set animaHere to false when an "Anima" object exits the collider

            if (questMessage != null)
                questMessage.SetActive(false);

            if (actionMessage != null)
                actionMessage.SetActive(false);
        }
    }

    private void Update()
    {
        if (turnedOn) return; // If turnedOn is true, exit the method and don't allow interactions

        if (Input.GetKeyDown(KeyCode.G) && animaHere && uiHandler != null && uiHandler.hasFire)
        {
            GameObject fuego = GameObject.FindGameObjectWithTag("Fuego");

            if (fuego != null)
            {
                Animator fuegoAnimator = fuego.GetComponent<Animator>();

                if (fuegoAnimator != null)
                {
                    uiHandler.hasFire = false;

                    fuegoAnimator.SetTrigger("Off");
                    fuego.SetActive(false); 

                    Destroy(fuego, 1f);
                    //altarPoint.SetActive(true);
                    fuegoObject.SetActive(true);
                    extinguisher.SetActive(true);

                    if(portalObject != null)
                    {

                        portalObject.SetActive(true); // Puedes pasar al siguiente nivel
                    }

                    //Instantiate(fuegoPrefab, transform.position, Quaternion.identity);
                    turnedOn = true;

                    // Instantiate fuegoPrefab after 2 seconds
                    Invoke("InstantiateAnimaScreen", 1f);

                    formHandler.UnlockForm(animaUnlocked);
                    
                }
            }
        }
    }

    
    private void InstantiateAnimaScreen()
    {
        // Instantiate animaScreen prefab
        Instantiate(animaScreen, transform.position, Quaternion.identity);
    }
    
}