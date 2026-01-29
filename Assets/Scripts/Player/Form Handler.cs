using UnityEngine;
using System.Collections; // Add this line for IEnumerator

public class FormHandler : MonoBehaviour
{
    [Header("Form Prefabs")]
    public GameObject knightFormPrefab;
    public GameObject squirrelFormPrefab;
    public GameObject frogFormPrefab;
    public GameObject vultureFormPrefab;
    public GameObject octopusFormPrefab;

    public GameObject poofPrefab;

    public float yOffset;

    [Header("Transition Animation")]
    public Animation transitionAnimation;

    private GameObject currentPlayerForm;

    public bool canTransform = true;

    // Array to track the locked/unlocked status of each form
    public bool[] formsUnlocked;

    private void Start()
    {
        SwitchForm(knightFormPrefab); // Start with the knight form

        // Initialize the formsUnlocked array with the correct size

        /*
        formsUnlocked = new bool[5]; // Assuming you have 5 forms
                                     // Set all elements to false initially
        for (int i = 0; i < formsUnlocked.Length; i++)
        {
            formsUnlocked[i] = false;
        }
        */

        // Initialize the formsUnlocked array only if it is null
        if (formsUnlocked == null)
        {
            formsUnlocked = new bool[5]; // Assuming you have 5 forms
                                         // Set all elements to false initially
            for (int i = 0; i < formsUnlocked.Length; i++)
            {
                formsUnlocked[i] = false;
            }
        }


    }

    private void Update()
    {
        if (!canTransform)
        {
            return;
        }

        // Check for key presses to switch forms
        if (Input.GetKeyDown(KeyCode.Alpha1) && formsUnlocked[0])
        {
            SwitchForm(knightFormPrefab);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2) && formsUnlocked[1])
        {
            SwitchForm(squirrelFormPrefab);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3) && formsUnlocked[2])
        {
            SwitchForm(frogFormPrefab);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4) && formsUnlocked[3])
        {
            SwitchForm(vultureFormPrefab);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha5) && formsUnlocked[4])
        {
            SwitchForm(octopusFormPrefab);
        }
    }

    private void SwitchForm(GameObject newFormPrefab)
    {
        TransformationRestriction restrictionScript = GetComponentInChildren<TransformationRestriction>();

        if (restrictionScript != null && !restrictionScript.canTransform)
        {
            Debug.Log("Cannot transform because child object's canTransform is false.");
            return;
        }

        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, 0.5f);
        foreach (Collider2D collider in colliders)
        {
            if (collider.CompareTag("Restriction"))
            {
                Debug.Log("Cannot transform here due to collision with a restriction object.");
                return;
            }
        }

        Vector3 currentFormPosition = currentPlayerForm != null ? currentPlayerForm.transform.position : transform.position;
        Vector3 newPosition = new Vector3(currentFormPosition.x, currentFormPosition.y + yOffset, currentFormPosition.z);

        if (currentPlayerForm != null)
        {
            Destroy(currentPlayerForm);
        }

        currentPlayerForm = Instantiate(poofPrefab, newPosition, Quaternion.identity);
        currentPlayerForm = Instantiate(newFormPrefab, newPosition, Quaternion.identity);
        currentPlayerForm.transform.parent = transform;

        if (transitionAnimation != null)
        {
            transitionAnimation.Play();
        }
    }

    // Method to unlock a specific form
    public void UnlockForm(int formIndex)
    {
        if (formIndex >= 0 && formIndex < formsUnlocked.Length)
        {
            if (formIndex == 1)
            {
                formsUnlocked[0] = true; // Unlock the BASIC form
                formsUnlocked[formIndex] = true; // Unlock the form
                Debug.Log("Form " + (formIndex + 1) + " unlocked!"); // Form indices start from 1
            }
            else 
            {
                formsUnlocked[formIndex] = true; // Unlock the form
                Debug.Log("Form " + (formIndex + 1) + " unlocked!"); // Form indices start from 1}
            }
        }
        else
        {
            Debug.LogWarning("Invalid form index!");
        }
    }
}