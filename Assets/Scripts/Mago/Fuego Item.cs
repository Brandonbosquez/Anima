using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class FuegoItem : MonoBehaviour
{
    public string animaTag = "Anima"; // Tag of the object to follow
    public string altarTag = "Altar"; // Tag of the altar to follow if found
    public float hoverHeightOffset = 1f; // Offset from the top of the character
    public float hoverSpeed = 1f; // Speed of hovering

    private GameObject animaObject; // Reference to the object tagged as "Anima"
    private GameObject altarObject; // Reference to the object tagged as "Altar"

    private void Update()
    {
        // If the "Altar" object is not found yet, find it
        if (altarObject == null)
        {
            altarObject = GameObject.FindGameObjectWithTag(altarTag);
        }

        // If the "Altar" object is found, move the fuego item to hover over it
        if (altarObject != null)
        {
            // Calculate the target hover height based on the altar's position
            float targetHoverHeight = altarObject.transform.position.y + hoverHeightOffset;

            // Calculate the target position
            Vector3 targetPosition = new Vector3(altarObject.transform.position.x, targetHoverHeight, altarObject.transform.position.z);

            // Move the fuego item towards the target position
            transform.position = Vector3.Lerp(transform.position, targetPosition, hoverSpeed * Time.deltaTime);
            Destroy(gameObject);
        }
        // If the "Altar" object is not found, try to find the object tagged as "Anima"
        else
        {
            // If the "Anima" object is not found yet, find it
            if (animaObject == null)
            {
                animaObject = GameObject.FindGameObjectWithTag(animaTag);
            }

            // If the "Anima" object is found, move the fuego item to hover over it
            if (animaObject != null)
            {
                // Calculate the target hover height based on the character's height
                float targetHoverHeight = animaObject.transform.position.y + hoverHeightOffset;

                // Calculate the target position
                Vector3 targetPosition = new Vector3(animaObject.transform.position.x, targetHoverHeight, animaObject.transform.position.z);

                // Move the fuego item towards the target position
                transform.position = Vector3.Lerp(transform.position, targetPosition, hoverSpeed * Time.deltaTime);
            }
        }
    }
}
