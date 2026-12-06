
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    public static GameController Instance { get; private set; }

    [SerializeField] string overworldScene = "Dungeon1";
    [SerializeField] string battleScene = "Battle System";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void StartBattle()
    {
        SceneManager.LoadScene(battleScene);
    }

    public void EndBattle()
    {
        SceneManager.LoadScene(overworldScene);
    }
}
