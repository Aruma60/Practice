using UnityEngine;

public class BattleSceneController : MonoBehaviour
{
    [SerializeField] Battlesystem battleSystem;

    private void Start()
    {
        battleSystem.OnBattleOver += HandleBattleOver;

        battleSystem.StartBattle(
            GameController.Instance.CurrentPlayerParty,
            GameController.Instance.CurrentWildUnit
        );
    }

    private void OnDestroy()
    {
        if (battleSystem != null)
            battleSystem.OnBattleOver -= HandleBattleOver;
    }

    private void HandleBattleOver(bool won)
    {
        GameController.Instance.EndBattle();
    }
}