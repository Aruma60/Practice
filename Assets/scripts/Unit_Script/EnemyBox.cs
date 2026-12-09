using UnityEngine;

public class EnemyEncounter : MonoBehaviour
{
    [SerializeField] UnitBase unitBase;
    [SerializeField] int level;
    [SerializeField] string enemyID;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetDefeatedEnemies()
    {
        defeatedEnemies.Clear();
    }
    public static System.Collections.Generic.HashSet<string> defeatedEnemies =
        new System.Collections.Generic.HashSet<string>();

    private bool battleStarted = false;
    private Unit wildUnit;

    private void Awake()
    {
        if (defeatedEnemies.Contains(enemyID))
        {
            Destroy(gameObject);
            return;
        }

        wildUnit = new Unit(unitBase, level);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (battleStarted)
            return;

        if (other.CompareTag("Player"))
        {
            Squad playerParty = Squad.Instance;

            if (playerParty == null || GameController.Instance == null)
            {
                Debug.LogError("Player party or GameController not found!");
                return;
            }

            battleStarted = true;

            GameController.Instance.StartBattle(
                playerParty,
                wildUnit,
                enemyID
            );
        }
    }
}