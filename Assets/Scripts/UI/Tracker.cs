using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tracker : MonoBehaviour
{
    public string targetTag = "Anima"; // Tag of the target object
    public float smoothSpeed = 0.125f; // Smoothing speed for following the target

    private GameObject target; // Reference to the target object

    private void Update()
    {
        // Find the target GameObject with the specified tag every frame
        FindTarget();

        // Check if the target GameObject exists
        if (target != null)
        {
            // Get the target position
            Vector3 desiredPosition = target.transform.position;

            // Smoothly move towards the target position
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

            // Update the position of the Tracker GameObject
            transform.position = smoothedPosition;
        }
    }

    private void FindTarget()
    {
        // Find the target GameObject with the specified tag
        target = GameObject.FindGameObjectWithTag(targetTag);

        // Check if the target GameObject was found
        if (target == null)
        {
            Debug.LogWarning("Tracker: Target GameObject with tag '" + targetTag + "' not found!");
        }
    }
}