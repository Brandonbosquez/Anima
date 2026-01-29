using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Water : MonoBehaviour
{
    public float defaultSurfaceLevel = 0.3f;
    private BuoyancyEffector2D buoyancyEffector;

    void Start()
    {
        buoyancyEffector = GetComponent<BuoyancyEffector2D>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Anima")
        {
            Interactions interactions = other.gameObject.GetComponent<Interactions>();
            if (interactions != null && interactions.canSwim)
            {
                buoyancyEffector.surfaceLevel = 0;
            }
            else
            {
                buoyancyEffector.surfaceLevel = defaultSurfaceLevel;
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.tag == "Anima")
        {
            buoyancyEffector.surfaceLevel = defaultSurfaceLevel;
        }
    }
}

