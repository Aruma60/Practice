using UnityEngine;

public class EnemyEncounter : MonoBehaviour
{
    [SerializeField] UnitBase unitBase;
    [SerializeField] int level;

    private bool battleStarted = false;
    private Unit wildUnit;

    private void Awake()
    {
        wildUnit = new Unit(unitBase, level);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (battleStarted)
            return;

        if (other.CompareTag("Player"))
        {
            Squad playerParty = Squad.Instance;

            if (playerParty == null)
            {
                Debug.LogError("Player party not found!");
                return;
            }

            if (GameController.Instance == null)
            {
                Debug.LogError("GameController not found!");
                return;
            }

            battleStarted = true;

            GameController.Instance.StartBattle(playerParty, wildUnit);
        }
    }
}