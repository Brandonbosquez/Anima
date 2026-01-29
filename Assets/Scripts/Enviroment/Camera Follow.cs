using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public string tagToFollow = "Anima"; // Tag of the element to follow
    public float smoothness = 5f; // Smoothing factor for camera movement
    public float yOffset = 2f; // Vertical offset to adjust camera height

    private Vector3 targetPosition;

    // Update is called once per frame
    void Update()
    {
        // Find the target to follow
        Transform targetTransform = GetTargetToFollow();

        // Smoothly interpolate towards the target position
        if (targetTransform != null)
        {
            targetPosition = targetTransform.position + new Vector3(0, yOffset, -5); // Adjusted offset with yOffset
            transform.position = Vector3.Lerp(transform.position, targetPosition, smoothness * Time.deltaTime);
        }
    }

    // Function to find the target to follow
    private Transform GetTargetToFollow()
    {
        if (player != null && player.childCount > 0)
        {
            return player.GetChild(0);
        }
        else if (player != null)
        {
            return player;
        }
        else
        {
            GameObject elementToFollow = GameObject.FindGameObjectWithTag(tagToFollow);
            if (elementToFollow != null)
            {
                return elementToFollow.transform;
            }
            else
            {
                Debug.LogWarning("No player or element with tag '" + tagToFollow + "' found to follow.");
                return null;
            }
        }
    }
}

