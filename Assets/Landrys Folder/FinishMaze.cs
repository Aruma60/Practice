using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishMaze : MonoBehaviour
{
    public GameObject finishText;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        Debug.Log("Player reached finish!");

        finishText.SetActive(true);

        StartCoroutine(Restart());
    }

    IEnumerator Restart()
    {
        yield return new WaitForSeconds(5f);

        foreach (GameObject obj in FindObjectsOfType<GameObject>())
        {
            if (obj.scene.name == "DontDestroyOnLoad")
            {
                Destroy(obj);
            }
        }

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}