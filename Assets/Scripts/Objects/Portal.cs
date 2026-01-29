using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Portal : MonoBehaviour
{
    public GameObject endScreenPrefab;

    private bool sceneLoaded = false;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!sceneLoaded && collision.gameObject.CompareTag("Anima"))
        {
            // Enable the end screen prefab
            Instantiate(endScreenPrefab);

            // Pause the game
            Time.timeScale = 0f;

            sceneLoaded = true;
        }
    }

    private void Update()
    {
        if (sceneLoaded && Input.GetKeyDown(KeyCode.Return))
        {
            LoadNextScene();
        }
    }

    private void LoadNextScene()
    {
        int currentSceneIndex = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;

        if (nextSceneIndex < UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings)
        {
            // Load the next scene
            UnityEngine.SceneManagement.SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            // If there are no more scenes to load, resume the game
            Time.timeScale = 1f;
        }
    }
}
