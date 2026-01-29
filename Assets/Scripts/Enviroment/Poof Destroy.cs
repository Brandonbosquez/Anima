using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoofDestroy : MonoBehaviour
{
    public float duration = 0.7f;
    void Start()
    {
        // Call the DestroyPoof method after 1 second
        Invoke("DestroyPoof", duration);
    }

    void DestroyPoof()
    {
        // Destroy the GameObject this script is attached to
        Destroy(gameObject);
    }
}
