using UnityEngine;
using UnityEngine.SceneManagement;

public class Battle : MonoBehaviour
{
    void Start()
    {

    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            SceneManager.LoadScene(Battle System);
        }
    }
}