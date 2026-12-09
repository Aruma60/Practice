using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    public static GameController Instance { get; private set; }

    [SerializeField] string overworldScene = "Dungeon1";
    [SerializeField] string battleScene = "Battle System";

    public Squad CurrentPlayerParty { get; private set; }
    public Unit CurrentWildUnit { get; private set; }
    public string CurrentEnemyID { get; private set; }

    private bool isInBattle = false;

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

    public void StartBattle(Squad playerParty, Unit wildUnit, string enemyID)
    {
        if (isInBattle || playerParty == null || wildUnit == null)
            return;

        isInBattle = true;
        CurrentPlayerParty = playerParty;
        CurrentWildUnit = wildUnit;
        CurrentEnemyID = enemyID;

        SceneManager.LoadScene(battleScene);
    }

    public void EndBattle()
    {
        if (!isInBattle)
            return;

        isInBattle = false;
        CurrentPlayerParty = null;
        CurrentWildUnit = null;
        CurrentEnemyID = null;

        SceneManager.LoadScene(overworldScene);
    }
}