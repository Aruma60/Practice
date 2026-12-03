using UnityEngine;
using UnityEngine.SceneManagement;

public class Battle : MonoBehaviour
{
    public void LoadNextScene()
    {
        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        SceneManager.LoadScene(nextIndex);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            LoadNextScene();
        }
    }
}