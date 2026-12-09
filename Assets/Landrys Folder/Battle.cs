using UnityEngine;
using UnityEngine.SceneManagement;

public class NextSceneOnTouch : MonoBehaviour
{
    [SerializeField] private bool loopToFirstScene = true;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerPosition.Instance.SavePosition(other.transform.position);

            LoadNextScene();
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerPosition.Instance.SavePosition(other.transform.position);

            LoadNextScene();
            Destroy(gameObject);
        }
    }

    private void LoadNextScene()
    {
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(nextSceneIndex);
        else if (loopToFirstScene)
            SceneManager.LoadScene(0);
        else
            Debug.LogWarning("beuh");
    }
}