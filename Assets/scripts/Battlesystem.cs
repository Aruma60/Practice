
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum BattleState
{
    START,
    ACTIONSELECTION,
    MOVESELECTION,
    PERFORMMOVE,
    BATTLEOVER
}

public class Battlesystem : MonoBehaviour
{
    [SerializeField] BattleUnit playerUnit;
    [SerializeField] BattleUnit enemyUnit;
    [SerializeField] BattleDialogueBox dialogueBox;
    [SerializeField] PartyScreen partyScreen;


    public event Action<bool> OnBattleOver;

    Squad playerParty;
    Unit wildUnit;

    public BattleState state;
    int currentAction;
    int currentMove;

    public void StartBattle(Squad playerParty, Unit wildUnit)
    {
        this.playerParty = playerParty;
        this.wildUnit = wildUnit;

        StartCoroutine(SetupBattle());
    }

    public IEnumerator SetupBattle()
    {
        if (playerParty == null || wildUnit == null)
        {
            Debug.LogError("Player party or wild enemy is missing!");
            yield break;
        }

        if (playerUnit == null || enemyUnit == null || dialogueBox == null)
        {
            Debug.LogError("A BattleUnit or BattleDialogueBox reference is missing!");
            yield break;
        }

        Unit firstPlayerUnit = playerParty.GetHealthyUnit();

        if (firstPlayerUnit == null)
        {
            Debug.LogError("The player party has no healthy units!");
            BattleOver(false);
            yield break;
        }

        playerUnit.Setup(firstPlayerUnit);
        enemyUnit.Setup(wildUnit);

        partyScreen.Init();

        if (playerUnit.unit == null || enemyUnit.unit == null)
            yield break;

        dialogueBox.SetMoveNames(playerUnit.unit.Moves);

        yield return dialogueBox.TypeDialogue(
            $"{enemyUnit.unit.Base.Name} is ready for battle!"
        );

        ActionSelection();
    }

    void ActionSelection()
    {
        state = BattleState.ACTIONSELECTION;

        StartCoroutine(dialogueBox.TypeDialogue("What will you do?"));
        dialogueBox.EnableActionSelector(true);
    }

    public void MoveSelection()
    {
        state = BattleState.MOVESELECTION;

        dialogueBox.EnableActionSelector(false);
        dialogueBox.EnableDialogueText(false);
        dialogueBox.EnableMoveSelector(true);
    }

    IEnumerator PlayMove()
    {
        Move move = playerUnit.unit.Moves[currentMove];

        yield return RunMove(playerUnit, enemyUnit, move);

        if (state == BattleState.PERFORMMOVE)
            yield return EnemyMove();
    }

    IEnumerator EnemyMove()
    {
        state = BattleState.PERFORMMOVE;

        Move move = enemyUnit.unit.GetRandomMove();

        yield return RunMove(enemyUnit, playerUnit, move);

        if (state == BattleState.PERFORMMOVE)
            ActionSelection();
    }

    public IEnumerator RunMove(
        BattleUnit sourceUnit,
        BattleUnit targetUnit,
        Move move)
    {
        state = BattleState.PERFORMMOVE;

        yield return dialogueBox.TypeDialogue(
            $"{sourceUnit.unit.Base.Name} used {move.Base.name}"
        );

        if (move.Base.Category == MoveCategory.Status)
        {
            yield return RunMoveEffects(move, sourceUnit.unit, targetUnit.unit);
        }
        else
        {
            var damageDetails = targetUnit.unit.TakeDamage(
                        move,
                        sourceUnit.unit
                    );

            targetUnit.Hud.UpdateHP();
            yield return ShowDamageDetails(damageDetails);
        }

        

        if (targetUnit.unit.HP <= 0)
        {
            yield return dialogueBox.TypeDialogue(
                $"{targetUnit.unit.Base.Name} perished"
            );

            yield return new WaitForSeconds(2f);

            yield return CheckForBattleOver(targetUnit);
        }
    }

    IEnumerator RunMoveEffects(Move move, Unit source, Unit target)
    {
        var effects = move.Base.Effects;
        if (effects.Boosts != null)
        {
            if (move.Base.Target == MoveTarget.Self)
                source.ApplyBoosts(effects.Boosts);
            else
                target.ApplyBoosts(effects.Boosts);
        }

        yield return ShowStatusChanges(source);
        yield return ShowStatusChanges(target);

    }
    IEnumerator CheckForBattleOver(BattleUnit faintedUnit)
    {
        if (!faintedUnit.IsPlayerUnit)
        {
            int xpGain = Mathf.FloorToInt(
                (faintedUnit.unit.Base.ExpYield * faintedUnit.unit.Level) / 7f
            );

            playerUnit.unit.XP += xpGain;

            yield return dialogueBox.TypeDialogue(
                $"{playerUnit.unit.Base.Name} gained {xpGain} XP!"
            );

            playerUnit.Hud.UpdateXP();

            while (playerUnit.unit.CheckForLevelUp())
            {
                playerUnit.Hud.SetLevel();

                playerUnit.Hud.UpdateXP();

                yield return dialogueBox.TypeDialogue(
                    $"{playerUnit.unit.Base.Name} grew to level {playerUnit.unit.Level}!"
                );

                // Check if the unit can learn a new move
                var newMove = playerUnit.unit.GetLearnableMoveAtCurrentLevel();

                if (newMove != null)
                {
                    if (playerUnit.unit.Moves.Count < UnitBase.MaxNumberOfMoves)
                    {
                        playerUnit.unit.LearnMove(newMove);

                        yield return dialogueBox.TypeDialogue(
                            $"{playerUnit.unit.Base.Name} learned {newMove.Base.name}!"
                        );

                        dialogueBox.SetMoveNames(playerUnit.unit.Moves);
                    }
                    else
                    {
                        yield return dialogueBox.TypeDialogue(
                            $"{playerUnit.unit.Base.Name} wants to learn {newMove.Base.name}, but already knows four moves!"
                        );
                    }
                }
            }

            BattleOver(true);
            yield break;
        }

        Unit nextUnit = playerParty.GetHealthyUnit();

        if (nextUnit != null)
        {
            playerUnit.Setup(nextUnit);

            dialogueBox.SetMoveNames(nextUnit.Moves);

            yield return dialogueBox.TypeDialogue(
                $"It's your turn, {nextUnit.Base.Name}!"
            );

            ActionSelection();
        }
        else
        {
            BattleOver(false);
        }
    }

    void BattleOver(bool won)
    {
        state = BattleState.BATTLEOVER;

        if (won)
        {
            EnemyEncounter.defeatedEnemies.Add(
                GameController.Instance.CurrentEnemyID
            );
        }

        playerParty.Units.ForEach(u => u.OnBattleOver());

        OnBattleOver?.Invoke(won);
    }
    public IEnumerator ShowDamageDetails(DamageDetails damageDetails)
    {
        if (damageDetails.Critical > 1f)
            yield return dialogueBox.TypeDialogue("A critical hit!");
    }

    IEnumerator ShowStatusChanges(Unit unit)
    {
        while (unit.StatusChanges.Count > 0)
        {
            var message = unit.StatusChanges.Dequeue();
            yield return dialogueBox.TypeDialogue(message);
        }
    }

    void ChooseFirstTurn()
    {
        if (playerUnit.unit.Speed >= enemyUnit.unit.Speed)
            ActionSelection();
        else
            StartCoroutine(EnemyMove());
    }


    void Update()
    {
        if (state == BattleState.ACTIONSELECTION)
        {
            HandleActionSelection();
        }
        else if (state == BattleState.MOVESELECTION)
        {
            HandleMoveSelection();
        }
    }

    void HandleActionSelection()
    {
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            if (currentAction < 2)
                currentAction++;
        }
        else if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            if (currentAction > 0)
                currentAction--;
        }

        dialogueBox.UpdateActionSelection(currentAction);

        if (Input.GetKeyDown(KeyCode.Z))
        {
            if (currentAction == 0)
            {
                dialogueBox.EnableActionSelector(false);
                dialogueBox.EnableDialogueText(true);

                StartCoroutine(PlayBasicAttack());
            }
            else if (currentAction == 1)
            {
                MoveSelection();
            }
            else if (currentAction == 2)
            {
               
                OpenPartyScreen();
            }
        }
    }

    void OpenPartyScreen()
    {
        dialogueBox.EnableActionSelector(false);
        dialogueBox.EnableDialogueText(false);

        partyScreen.SetPartyData(playerParty.Units);
        partyScreen.gameObject.SetActive(true);
    }

    IEnumerator PlayBasicAttack()
    {
        state = BattleState.PERFORMMOVE;

        yield return dialogueBox.TypeDialogue(
            $"{playerUnit.unit.Base.Name} used Fight!"
        );

        
        var damageDetails = enemyUnit.unit.TakeBasicAttack(playerUnit.unit);

        
        int mpRestored = Mathf.CeilToInt(playerUnit.unit.MaxMp * 0.35f);

        playerUnit.unit.RestoreMp(mpRestored);

        
        enemyUnit.Hud.UpdateHP();
        playerUnit.Hud.UpdateMP();

        yield return ShowDamageDetails(damageDetails);

        if (enemyUnit.unit.HP <= 0)
        {
            yield return dialogueBox.TypeDialogue(
                $"{enemyUnit.unit.Base.Name} perished!"
            );

            yield return new WaitForSeconds(2f);

            yield return CheckForBattleOver(enemyUnit);
            yield break;
        }

        
        if (state == BattleState.PERFORMMOVE)
            yield return EnemyMove();
    }
    void HandleMoveSelection()
    {
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            if (currentMove < playerUnit.unit.Moves.Count - 1)
                currentMove++;
        }
        else if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            if (currentMove > 0)
                currentMove--;
        }
        else if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            if (currentMove < playerUnit.unit.Moves.Count - 2)
                currentMove += 2;
        }
        else if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            if (currentMove > 1)
                currentMove -= 2;
        }
         
      
            

        dialogueBox.UpdateMoveSelection(currentMove);

        if (Input.GetKeyDown(KeyCode.Z))
        {
            if (playerUnit.unit.Moves.Count == 0)
                return;

            Move selectedMove = playerUnit.unit.Moves[currentMove];

            if (playerUnit.unit.UseMp(selectedMove.Mpcost))
            {
                Debug.Log("Remaining MP: " + playerUnit.unit.Mp);

                playerUnit.Hud.UpdateMP();

                dialogueBox.EnableMoveSelector(false);
                dialogueBox.EnableDialogueText(true);

                StartCoroutine(PlayMove());
            }
            else
            {
          
                StartCoroutine(
                    dialogueBox.TypeDialogue("Not enough MP!")

                );


                ActionSelection();
            }
        }
    }
}
