using UnityEngine;
using UnityEngine.SceneManagement;

public class NextSceneOnTouch : MonoBehaviour
{
    [Tooltip("If true, loops back to scene 0 after the final scene.")]
    [SerializeField] private bool loopToFirstScene = true;

    // For 3D Games
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            LoadNextScene();
        }
    }

    // For 2D Games (uses BoxCollider2D, CircleCollider2D, etc.)
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            LoadNextScene();
        }
    }

    private void LoadNextScene()
    {
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;

        // Check if there is a next scene in Build Settings
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
        else if (loopToFirstScene)
        {
            SceneManager.LoadScene(0);
        }
        else
        {
            Debug.LogWarning("No more scenes in Build Settings!");
        }
    }
}
