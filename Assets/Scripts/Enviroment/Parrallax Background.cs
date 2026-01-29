using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    // Tag to identify child objects to follow
    public string tagToFollow = "Anima";
    public float parallaxFactor = 0.5f;
    private Vector3[] lastChildPositions;

    private void Start()
    {
        InitializeLastChildPositions();
    }

    private void InitializeLastChildPositions()
    {
        // Find all child objects of the player with the specified tag
        GameObject[] children = GameObject.FindGameObjectsWithTag(tagToFollow);

        // Check if any child objects were found
        if (children.Length == 0)
        {
            Debug.LogError("No child objects found with tag: " + tagToFollow);
            return;
        }

        // Initialize the array to store the last positions of the child objects
        lastChildPositions = new Vector3[children.Length];

        // Store the initial positions of the child objects
        for (int i = 0; i < children.Length; i++)
        {
            lastChildPositions[i] = children[i].transform.position;
        }
    }

    private void FixedUpdate()
    {
        // Check if the lastChildPositions array is null or empty
        if (lastChildPositions == null || lastChildPositions.Length == 0)
        {
            // Return early if the array is not properly initialized
            return;
        }

        // Find all child objects of the player with the specified tag
        GameObject[] children = GameObject.FindGameObjectsWithTag(tagToFollow);

        // Loop through each child object and update its position
        for (int i = 0; i < children.Length && i < lastChildPositions.Length; i++)
        {
            // Calculate parallax offset based on child's movement
            float parallaxOffsetX = (lastChildPositions[i].x - children[i].transform.position.x) * parallaxFactor;

            // Calculate the target position for the background
            Vector3 backgroundTargetPosX = new Vector3(transform.position.x - parallaxOffsetX, transform.position.y, transform.position.z);

            // Update the background's position
            transform.position = backgroundTargetPosX;

            // Update the last position of the child object for the next frame
            lastChildPositions[i] = children[i].transform.position;
        }
    }
}


