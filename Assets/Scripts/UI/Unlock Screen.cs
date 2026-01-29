using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnlockScreen : MonoBehaviour
{
    public Animator animator;

    private void Start()
    {
        StartCoroutine(WaitAndPause());
    }

    private IEnumerator WaitAndPause()
    {
        yield return new WaitForSeconds(1f); // Wait for one second

        Time.timeScale = 0f; // Pause the game
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            UnpauseAndDestroy();
        }
    }

    public void UnpauseAndDestroy()
    {
        Time.timeScale = 1f; // Unpause the game
        animator.SetTrigger("FadeOut"); // Trigger fade-out animation

        // Destroy the unlock screen object after 2 seconds
        Destroy(gameObject, 2f);
    }
}

