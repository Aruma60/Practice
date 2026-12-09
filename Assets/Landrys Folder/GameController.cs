
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState
{
    FREE_ROAM,
    MENU,
    BATTLE, 
    MAIN_MENU
}

public class GameController : MonoBehaviour
{
    public static GameController Instance { get; private set; }
    


    [SerializeField] string overworldScene = "Dungeon1";
    [SerializeField] string battleScene = "Battle System";
    [SerializeField] MenuController menuController;

    public Squad CurrentPlayerParty { get; private set; }
    public Unit CurrentWildUnit { get; private set; }
    public string CurrentEnemyID { get; private set; }

    public GameState State { get; private set; } = GameState.FREE_ROAM;

    private bool isInBattle = false;


    public void StartNewGame()
    {
        State = GameState.FREE_ROAM;
        isInBattle = false;

        CurrentPlayerParty = null;
        CurrentWildUnit = null;
        CurrentEnemyID = null;

        SceneManager.LoadScene(overworldScene);
    }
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

    private void Start()
    {
        if (menuController != null)
        {
            menuController.OnMenuSelected += OnMenuSelected;
            menuController.OnBack += () => State = GameState.FREE_ROAM;
        }
        else
        {
            Debug.LogError("MenuController reference is missing!");
        }
    }

    private void Update()
    {
        if (State == GameState.FREE_ROAM)
        {
            if (Input.GetKeyDown(KeyCode.Return))
            {
                State = GameState.MENU;
                menuController.OpenMenu();
            }
        }
        else if (State == GameState.MENU)
        {
            menuController.HandleUpdate();
        }
    }

    private void OnMenuSelected(int selectedItem)
    {
        State = GameState.FREE_ROAM;

        if (selectedItem == 0)
        {
            Debug.Log("Party selected - coming soon!");
        }
        else if (selectedItem == 1)
        {
            Debug.Log("Bag selected - coming soon!");
        }
    }

    public void StartBattle(Squad playerParty, Unit wildUnit, string enemyID)
    {
        if (isInBattle || playerParty == null || wildUnit == null)
            return;

        isInBattle = true;
        State = GameState.BATTLE;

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
        State = GameState.FREE_ROAM;

        CurrentPlayerParty = null;
        CurrentWildUnit = null;
        CurrentEnemyID = null;

        SceneManager.LoadScene(overworldScene);
    }

    private void OnDestroy()
    {
        if (menuController != null)
        {
            menuController.OnMenuSelected -= OnMenuSelected;
        }
    }
}
