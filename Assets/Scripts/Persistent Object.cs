using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PersistentObject : MonoBehaviour
{
    // Ensure that only one instance of this object exists
    private static PersistentObject instance;

    private void Start()
    {
        // If another instance already exists, destroy this one
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // Otherwise, mark this instance as the singleton
        instance = this;

        // Ensure this GameObject persists across scene changes
        DontDestroyOnLoad(gameObject);
    }
}
