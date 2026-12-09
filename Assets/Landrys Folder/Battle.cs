using UnityEngine;
using UnityEngine.SceneManagement;

public class NextSceneOnTouch : MonoBehaviour
{
    [Tooltip("If true, loops back to scene 0 after the final scene.")]
    [SerializeField] private bool loopToFirstScene = true;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            LoadNextScene();
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            LoadNextScene();
            Destroy(gameObject);
            
        }
    }

    private void LoadNextScene()
    {
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;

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
            Debug.LogWarning("beuh");
        }
    }
}
